// Jyuno 플레이그라운드: 코드 편집기, 터미널 출력, 실행용 웹 워커를 관리합니다.
import { highlightLine } from './jyuno-highlight.js';

const STORAGE_KEY = 'jyuno.playground.code';
const BLOCK_OPENERS = /^\s*(if|else|while|repeat|for|func|struct|ttl|try|catch)\b/;

export function resolveDotnetUrl() {
    // index.html의 importmap에 지문(fingerprint)이 붙은 dotnet.js 경로가 있음
    try {
        const map = document.querySelector('script[type="importmap"]');
        const imports = map ? JSON.parse(map.textContent).imports || {} : {};
        const mapped = imports['./_framework/dotnet.js'];
        if (mapped) return new URL(mapped, document.baseURI).href;
    } catch { /* 무시 */ }
    return new URL('_framework/dotnet.js', document.baseURI).href;
}

/* ───────────────────────── 편집기 ───────────────────────── */

export class Editor {
    /**
     * options (2.0 플레이그라운드가 씀, 없으면 1.x 규칙):
     *   highlightLines(code) → 줄마다의 HTML, opensBlock(줄) → 다음 줄을 들여쓸지, lineBase(줄 번호의 시작), braces('}'를 치면 내어쓰기)
     */
    constructor(host, onRunShortcut, onChange, options = {}) {
        this.onChange = onChange;
        this.highlightLines = options.highlightLines ?? ((code) => code.split('\n').map(highlightLine));
        this.opensBlock = options.opensBlock ?? ((line) => BLOCK_OPENERS.test(line));
        this.lineBase = options.lineBase ?? 0;
        this.braces = options.braces ?? false;
        host.classList.add('editor');
        host.innerHTML = `
            <div class="editor-gutter" aria-hidden="true"><div class="editor-gutter-inner"></div></div>
            <div class="editor-body">
                <pre class="editor-highlight" aria-hidden="true"><code></code></pre>
                <textarea class="editor-input" spellcheck="false" autocapitalize="off" autocomplete="off" autocorrect="off" wrap="off" aria-label="Jyuno 코드 편집기"></textarea>
            </div>`;
        this.gutter = host.querySelector('.editor-gutter-inner');
        this.code = host.querySelector('.editor-highlight code');
        this.pre = host.querySelector('.editor-highlight');
        this.input = host.querySelector('.editor-input');
        this.errorLines = new Set();

        this.input.addEventListener('input', () => {
            this.errorLines.clear();
            this.render();
            this.onChange?.();
        });
        this.input.addEventListener('scroll', () => this.syncScroll());
        this.input.addEventListener('keydown', (e) => {
            if ((e.ctrlKey || e.metaKey) && e.key === 'Enter') {
                e.preventDefault();
                onRunShortcut(e.shiftKey);
                return;
            }
            if (e.key === 'Tab' && !e.ctrlKey && !e.metaKey && !e.altKey) {
                e.preventDefault();
                this.indent(e.shiftKey);
                return;
            }
            if (e.key === 'Enter' && !e.shiftKey && !e.isComposing) {
                e.preventDefault();
                const { value, selectionStart } = this.input;
                const lineStart = value.lastIndexOf('\n', selectionStart - 1) + 1;
                const current = value.slice(lineStart, selectionStart);
                let indentation = current.match(/^\s*/)[0];
                if (this.opensBlock(current)) indentation += '    ';
                this.insert('\n' + indentation);
                return;
            }
            // 중괄호 문법(2.0): 빈 줄에서 '}'나 ']'를 치면 한 단계 내어씀
            if (this.braces && (e.key === '}' || e.key === ']') && !e.ctrlKey && !e.metaKey && !e.altKey) {
                const { value, selectionStart, selectionEnd } = this.input;
                const lineStart = value.lastIndexOf('\n', selectionStart - 1) + 1;
                const before = value.slice(lineStart, selectionStart);
                if (selectionStart === selectionEnd && /^ +$/.test(before)) {
                    e.preventDefault();
                    const keep = before.length - Math.min(4, before.length);
                    this.input.setSelectionRange(lineStart + keep, selectionStart);
                    this.insert(e.key);
                }
            }
        });
    }

    insert(text) {
        this.input.focus();
        // execCommand를 쓰면 실행 취소(Ctrl+Z) 기록이 유지됨
        if (!document.execCommand || !document.execCommand('insertText', false, text)) {
            this.input.setRangeText(text, this.input.selectionStart, this.input.selectionEnd, 'end');
            this.input.dispatchEvent(new Event('input'));
        }
    }

    indent(outdent) {
        const el = this.input;
        const { value, selectionStart, selectionEnd } = el;
        if (selectionStart === selectionEnd && !outdent) {
            this.insert('    ');
            return;
        }
        const start = value.lastIndexOf('\n', selectionStart - 1) + 1;
        const block = value.slice(start, selectionEnd);
        const changed = block.split('\n').map(l => outdent ? l.replace(/^( {1,4}|\t)/, '') : '    ' + l).join('\n');
        el.setSelectionRange(start, selectionEnd);
        this.insert(changed);
        el.setSelectionRange(start, start + changed.length);
    }

    get value() { return this.input.value; }

    set value(text) {
        this.input.value = text;
        this.errorLines.clear();
        this.render();
        this.input.scrollTop = 0;
        this.syncScroll();
    }

    /** 오류 줄 표시 (0부터 센 줄 위치, 없으면 -1) */
    setErrorLine(line) {
        this.setErrorLines(line >= 0 ? [line] : []);
    }

    /** 여러 줄에 오류 표시 (컴파일 오류). 첫 줄이 보이도록 스크롤 */
    setErrorLines(lines) {
        this.errorLines = new Set(lines.filter((l) => l >= 0));
        const line = lines.length ? Math.min(...lines) : -1;
        this.render();
        if (line >= 0) {
            const lineHeight = parseFloat(getComputedStyle(this.input).lineHeight) || 22;
            const target = line * lineHeight;
            if (target < this.input.scrollTop || target > this.input.scrollTop + this.input.clientHeight - lineHeight * 2)
                this.input.scrollTop = Math.max(0, target - this.input.clientHeight / 3);
        }
    }

    render() {
        const lines = this.highlightLines(this.input.value);
        let html = '';
        let gutter = '';
        for (let i = 0; i < lines.length; i++) {
            const cls = this.errorLines.has(i) ? ' class="line-error"' : '';
            html += `<span${cls}>${lines[i] || ' '}</span>\n`;
            gutter += `<div${cls}>${i + this.lineBase}</div>`;
        }
        this.code.innerHTML = html;
        this.gutter.innerHTML = gutter;
        this.syncScroll();
    }

    syncScroll() {
        const { scrollTop, scrollLeft } = this.input;
        this.pre.style.transform = `translate(${-scrollLeft}px, ${-scrollTop}px)`;
        this.gutter.style.transform = `translateY(${-scrollTop}px)`;
    }
}

/* ───────────────────────── 터미널 ───────────────────────── */

export class Terminal {
    constructor(host) {
        this.host = host;
        this.last = null;
        this.lastKind = null;
    }

    clear() {
        this.host.textContent = '';
        this.last = null;
        this.lastKind = null;
    }

    write(kind, text) {
        if (!text) return;
        const stick = this.host.scrollHeight - this.host.scrollTop - this.host.clientHeight < 40;
        if (this.lastKind === kind && this.last) {
            this.last.appendData(text);
        } else {
            const node = document.createTextNode(text);
            if (kind === 'out') {
                this.host.appendChild(node);
            } else {
                const span = document.createElement('span');
                span.className = 'term-' + kind;
                span.appendChild(node);
                this.host.appendChild(span);
            }
            this.last = node;
            this.lastKind = kind;
        }
        if (stick) this.host.scrollTop = this.host.scrollHeight;
    }

    /** 다음 출력이 새 줄에서 시작하도록 함 */
    breakLine() {
        const text = this.host.textContent;
        if (text.length && !text.endsWith('\n')) this.write('out', '\n');
    }
}

/* ───────────────────────── 플레이그라운드 ───────────────────────── */

/**
 * config (2.0 플레이그라운드가 씀, 없으면 1.x):
 *   workerUrl, dotnetUrl, storageKey, lineBase(결과의 줄 번호가 몇부터인지), editor(Editor의 options)
 */
export class Playground {
    constructor(root, dotnet, initialCode, config = {}) {
        this.dotnet = dotnet;
        this.config = config;
        this.storageKey = config.storageKey ?? STORAGE_KEY;
        this.lineBase = config.lineBase ?? 0;
        this.terminal = new Terminal(root.querySelector('[data-terminal]'));
        this.elapsed = root.querySelector('[data-elapsed]');
        this.editor = new Editor(root.querySelector('[data-editor]'),
            () => this.dotnet.invokeMethodAsync('RunShortcut'),
            () => this.save(),
            config.editor);
        this.editor.value = initialCode;
        this.runId = 0;
        this.requests = new Map();
        this.running = false;
        this.dotnetUrl = config.dotnetUrl ?? resolveDotnetUrl();
        this.startWorker();
    }

    save() {
        clearTimeout(this.saveTimer);
        this.saveTimer = setTimeout(() => {
            try { localStorage.setItem(this.storageKey, this.editor.value); } catch { /* 무시 */ }
        }, 300);
    }

    startWorker() {
        this.ready = false;
        const worker = new Worker(this.config.workerUrl ?? new URL('jyuno-worker.js', import.meta.url), { type: 'module' });
        this.worker = worker;
        const bootStarted = performance.now();
        worker.addEventListener('message', (e) => {
            if (worker !== this.worker) return;
            const data = e.data;
            switch (data.type) {
                case 'ready':
                    this.ready = true;
                    this.dotnet.invokeMethodAsync('OnWorkerReady', data.version, Math.round(performance.now() - bootStarted));
                    break;
                case 'boot-error':
                    this.dotnet.invokeMethodAsync('OnWorkerError', data.message);
                    break;
                case 'output':
                    this.output(data.kind, data.text);
                    break;
                case 'done':
                    if (this.requests.has(data.id)) {
                        this.requests.get(data.id)(data.result);
                        this.requests.delete(data.id);
                    }
                    else if (data.id === this.runId) this.finish(data.result);
                    break;
            }
        });
        worker.addEventListener('error', (e) => {
            if (worker !== this.worker) return;
            this.dotnet.invokeMethodAsync('OnWorkerError', e.message || '웹 워커를 시작하지 못했습니다.');
        });
        worker.postMessage({ type: 'boot', dotnetUrl: this.dotnetUrl });
    }

    output(kind, text) {
        switch (kind) {
            case 'clear': this.terminal.clear(); break;
            case 'title': this.dotnet.invokeMethodAsync('OnTitle', text); break;
            case 'notice': this.terminal.breakLine(); this.terminal.write('notice', text + '\n'); break;
            default: this.terminal.write(kind, text); break;
        }
    }

    run(stdin, options) {
        if (this.running) this.stop(true);
        this.terminal.clear();
        this.editor.setErrorLine(-1);
        this.running = true;
        this.runId++;
        this.started = performance.now();
        this.tick();
        this.worker.postMessage({ type: 'run', id: this.runId, code: this.editor.value, stdin, options });
        // 좁은 화면에서는 편집기 아래에 있는 터미널이 보이도록 스크롤
        if (window.matchMedia('(max-width: 900px)').matches) {
            const pane = this.terminal.host.closest('.pane');
            const rect = pane.getBoundingClientRect();
            if (rect.top > window.innerHeight * 0.6 || rect.bottom < 0)
                pane.scrollIntoView({ behavior: 'smooth', block: 'start' });
        }
    }

    tick() {
        if (!this.running) return;
        const ms = performance.now() - this.started;
        if (this.elapsed) this.elapsed.textContent = ms < 1000 ? `${Math.round(ms)}ms` : `${(ms / 1000).toFixed(1)}s`;
        requestAnimationFrame(() => this.tick());
    }

    finish(result) {
        this.running = false;
        if (result.errors?.length) this.editor.setErrorLines(result.errors.map((e) => e.line - this.lineBase));
        else if (result.line >= 0 && result.status !== 'ok') this.editor.setErrorLine(result.line - this.lineBase);
        this.dotnet.invokeMethodAsync('OnRunFinished', JSON.stringify(result));
    }

    /** 워커에 실행 말고 다른 요청을 보내고 결과를 기다림 (2.0: compile-js) */
    request(type, payload) {
        const id = 'req-' + (++this.requestId || (this.requestId = 1));
        return new Promise((resolve) => {
            this.requests.set(id, resolve);
            this.worker.postMessage({ type, id, ...payload });
        });
    }

    /** 실행중인 워커를 종료하고 새 워커를 띄움 */
    stop(silent) {
        if (!this.running) return;
        this.running = false;
        this.runId++;
        for (const resolve of this.requests.values()) resolve(null);
        this.requests.clear();
        this.worker.terminate();
        this.startWorker();
        if (!silent) {
            this.terminal.breakLine();
            this.terminal.write('notice', '실행을 중단했습니다.\n');
            this.dotnet.invokeMethodAsync('OnStopped', Math.round(performance.now() - this.started));
        }
    }

    getCode() { return this.editor.value; }

    setCode(code) {
        this.editor.value = code;
        this.save();
        this.terminal.clear();
    }

    focus() { this.editor.input.focus(); }

    async shareUrl() {
        const url = new URL(location.href);
        url.hash = 'code=' + await encodeCode(this.editor.value);
        return url.href;
    }

    dispose() {
        this.running = false;
        this.worker?.terminate();
        this.worker = null;
    }
}

/* ───────────────────────── 공유 링크 ───────────────────────── */

function toBase64Url(bytes) {
    let binary = '';
    for (let i = 0; i < bytes.length; i += 0x8000)
        binary += String.fromCharCode(...bytes.subarray(i, i + 0x8000));
    return btoa(binary).replace(/\+/g, '-').replace(/\//g, '_').replace(/=+$/, '');
}

function fromBase64Url(text) {
    const binary = atob(text.replace(/-/g, '+').replace(/_/g, '/'));
    return Uint8Array.from(binary, c => c.charCodeAt(0));
}

async function pipe(bytes, stream) {
    const out = new Blob([bytes]).stream().pipeThrough(stream);
    return new Uint8Array(await new Response(out).arrayBuffer());
}

async function encodeCode(code) {
    const bytes = new TextEncoder().encode(code);
    if (typeof CompressionStream === 'function')
        return 'z' + toBase64Url(await pipe(bytes, new CompressionStream('deflate-raw')));
    return 'b' + toBase64Url(bytes);
}

// 공유 링크로 열수 있는 코드의 최대 크기 (작은 링크가 아주 큰 코드로 풀려서 탭이 멈추지 않도록)
const MAX_SHARED_BYTES = 1 << 20;

// 압축을 풀면서 크기를 세고, 최대 크기를 넘으면 중단
async function inflateLimited(bytes, limit) {
    const reader = new Blob([bytes]).stream().pipeThrough(new DecompressionStream('deflate-raw')).getReader();
    const chunks = [];
    let total = 0;
    for (;;) {
        const { done, value } = await reader.read();
        if (done) break;
        total += value.length;
        if (total > limit) {
            await reader.cancel();
            throw new Error('shared code is too large');
        }
        chunks.push(value);
    }
    const out = new Uint8Array(total);
    let offset = 0;
    for (const c of chunks) { out.set(c, offset); offset += c.length; }
    return out;
}

async function decodeCode(encoded) {
    const kind = encoded[0];
    let bytes = fromBase64Url(encoded.slice(1));
    if (kind === 'z') bytes = await inflateLimited(bytes, MAX_SHARED_BYTES);
    if (bytes.length > MAX_SHARED_BYTES) throw new Error('shared code is too large');
    return new TextDecoder().decode(bytes);
}

/** 주소의 #code=... 에서 코드를 읽음 (없으면 null) */
export async function readSharedCode() {
    const match = location.hash.match(/code=([A-Za-z0-9_-]+)/);
    if (!match) return null;
    try { return await decodeCode(match[1]); } catch { return null; }
}

export function readSavedCode(key = STORAGE_KEY) {
    try { return localStorage.getItem(key); } catch { return null; }
}

export function create(root, dotnet, initialCode) {
    return new Playground(root, dotnet, initialCode);
}

export async function copyText(text) {
    try {
        await navigator.clipboard.writeText(text);
        return true;
    } catch {
        return false;
    }
}
