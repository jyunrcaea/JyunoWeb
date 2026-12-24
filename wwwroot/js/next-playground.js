// Jyuno 2.0 프리뷰 플레이그라운드: 1.x 플레이그라운드(playground.js)의 편집기, 터미널, 워커 관리를 그대로 쓰고
// 워커(jyuno-next-worker.js)와 .NET 런타임(next-engine/_framework), 문법 강조, 줄 번호(1부터)만 바꿉니다.
import { Playground, readSharedCode, readSavedCode as readSaved, copyText } from './playground.js';
import { highlightLines, highlight } from './jyuno2-highlight.js';

const STORAGE_KEY = 'jyuno.next.code';

export { readSharedCode, copyText };

export function readSavedCode() {
    return readSaved(STORAGE_KEY);
}

export function create(root, dotnet, initialCode) {
    const playground = new Playground(root, dotnet, initialCode, {
        workerUrl: new URL('jyuno-next-worker.js', import.meta.url),
        dotnetUrl: new URL('next-engine/_framework/dotnet.js', document.baseURI).href,
        storageKey: STORAGE_KEY,
        lineBase: 1,
        editor: {
            highlightLines,
            // 줄이 '{'나 '['(switch의 케이스 목록)로 끝나면 다음 줄을 들여씀
            opensBlock: (line) => /[{[]\s*(\/\/.*)?$/.test(line),
            lineBase: 1,
            braces: true,
        },
    });
    // Native JS로 바꾼 JavaScript를 받아 옴 (실행하지 않음)
    playground.compileJs = (options) => playground.request('compile-js', { code: playground.editor.value, options });
    return playground;
}

/** 2.0 코드 조각을 강조해서 넣음 (소개 페이지의 코드 블록) */
export function highlightElement(el) {
    el.innerHTML = highlight(el.textContent);
}

/**
 * 화면 없이 2.0 엔진만 띄움 (소개 페이지의 실행 방식 비교).
 * ready() → 버전, run(code, options) → 결과 (출력은 버림), dispose()
 */
export function createRunner() {
    const worker = new Worker(new URL('jyuno-next-worker.js', import.meta.url), { type: 'module' });
    const waiters = new Map();
    let id = 0;
    let settle;
    const ready = new Promise((resolve, reject) => { settle = { resolve, reject }; });
    worker.addEventListener('message', (e) => {
        const data = e.data;
        if (data.type === 'ready') settle.resolve(data.version);
        else if (data.type === 'boot-error') settle.reject(new Error(data.message));
        else if (data.type === 'done' && waiters.has(data.id)) {
            waiters.get(data.id)(data.result);
            waiters.delete(data.id);
        }
    });
    worker.addEventListener('error', (e) => settle.reject(new Error(e.message || '웹 워커를 시작하지 못했습니다.')));
    worker.postMessage({ type: 'boot', dotnetUrl: new URL('next-engine/_framework/dotnet.js', document.baseURI).href });
    return {
        ready: () => ready,
        async run(code, options) {
            await ready;
            return new Promise((resolve) => {
                waiters.set(++id, resolve);
                worker.postMessage({ type: 'run', id, code, stdin: '', options });
            });
        },
        dispose: () => worker.terminate(),
    };
}
