// Jyuno 2.0 프리뷰 실행 전용 웹 워커
// 사이트(1.x)와 별개로 빌드한 .NET 런타임(next-engine/_framework, Next/JyunoNext.csproj)을 띄워서 2.0 스크립트를 컴파일하고 실행합니다.
// Interpret와 JIT는 워커의 .NET이 실행하고, Native JS는 .NET이 JavaScript로 바꾼 코드를 이 워커의 JS 엔진이 실행합니다.

let exports = null;
let pending = [];

globalThis.jyunoHost = {
    post(kind, text) {
        self.postMessage({ type: 'output', kind, text });
    }
};

async function boot(dotnetUrl) {
    try {
        const { dotnet } = await import(dotnetUrl);
        const runtime = await dotnet.create();
        const config = runtime.getConfig();
        const assemblyExports = await runtime.getAssemblyExports(config.mainAssemblyName);
        exports = assemblyExports.JyunoNext.NextSandbox;
        const version = exports.Ping();
        self.postMessage({ type: 'ready', version });
        for (const message of pending)
            handle(message);
        pending = [];
    } catch (err) {
        self.postMessage({ type: 'boot-error', message: String(err && err.message || err) });
    }
}

function handle(data) {
    if (data.type === 'compile-js') {
        let result;
        try {
            result = JSON.parse(exports.CompileJs(data.code, data.options));
        } catch (err) {
            result = { status: 'error', message: String(err && err.message || err), line: -1 };
        }
        self.postMessage({ type: 'done', id: data.id, result });
        return;
    }
    if (data.type !== 'run')
        return;
    let result;
    try {
        const options = JSON.parse(data.options);
        result = options.mode === 'native-js'
            ? runNative(data.code, data.stdin, data.options)
            : JSON.parse(exports.Run(data.code, data.stdin, data.options));
    } catch (err) {
        result = { status: 'error', message: String(err && err.message || err), line: -1, elapsedMs: 0 };
    }
    self.postMessage({ type: 'done', id: data.id, result });
}

self.addEventListener('message', (e) => {
    const data = e.data;
    if (data.type === 'boot') {
        boot(data.dotnetUrl);
        return;
    }
    if (exports)
        handle(data);
    else
        pending.push(data);
});

/* ───────────────────────── Native JS ───────────────────────── */

const post = (kind, text) => globalThis.jyunoHost.post(kind, text);

/** C#의 NextSandbox.OutputWriter와 같은 규칙으로 출력을 모아서 보냄 */
class OutputBuffer {
    constructor() {
        this.buffer = '';
        this.total = 0;
        this.truncated = false;
        this.last = performance.now();
    }
    write(text) {
        if (this.truncated || !text) return;
        this.total += text.length;
        if (this.total > 2_000_000) {
            this.truncated = true;
            this.flush();
            post('notice', '출력이 너무 많아서 2,000,000자 이후로는 표시하지 않습니다.');
            return;
        }
        this.buffer += text;
        if (this.buffer.length > 16_384 || performance.now() - this.last > 50) this.flush();
    }
    echo(text) { this.flush(); post('input', text); }
    flush() {
        if (this.buffer) { post('out', this.buffer); this.buffer = ''; }
        this.last = performance.now();
    }
}

/** .NET의 StringReader와 같은 방식으로 한 줄씩 읽음 */
class StdinReader {
    constructor(text) { this.text = text; this.pos = 0; }
    readLine() {
        const s = this.text;
        if (this.pos >= s.length) return null;
        let i = this.pos;
        while (i < s.length && s[i] !== '\n' && s[i] !== '\r') i++;
        const line = s.slice(this.pos, i);
        this.pos = i < s.length && s[i] === '\r' && s[i + 1] === '\n' ? i + 2 : i + 1;
        return line;
    }
}

/** Next/NextSandbox.cs의 AddHostFunctions를 JS로 옮긴 것 (호스트 함수는 전체 이름으로 넘김) */
function hostFunctions(output) {
    let spawned = 0;
    return {
        'Game.Spawn': (name, count) => {
            if (count < 0) throw new Error('count는 0 이상이어야 합니다.');
            spawned += count;
            output.write(`[호스트] ${name} ${count}마리를 소환했습니다.\n`);
            return spawned;
        },
        'Game.Distance': (x, y) => Math.sqrt(x * x + y * y),
    };
}

function runNative(code, stdin, optionsJson) {
    const options = JSON.parse(optionsJson);
    const compiled = JSON.parse(exports.CompileJs(code, optionsJson));
    const base = { engine: 'native-js', compileMs: compiled.compileMs, elapsedMs: 0, inputExhausted: false };
    if (compiled.status !== 'ok')
        return { ...base, ...compiled, code: undefined };
    // 만든 코드는 전역 변수 JyunoProgram을 정의함. sourceURL은 스택 트레이스에서 이 코드를 알아보게 함
    const program = new Function(compiled.code + '\n//# sourceURL=main.uno.js\nreturn JyunoProgram;')();
    const output = new OutputBuffer();
    const reader = new StdinReader(stdin.replace(/\r\n/g, '\n'));
    let inputExhausted = false;
    const started = performance.now();
    const r = program.run({
        write: (text) => output.write(text),
        readLine: () => {
            const line = reader.readLine();
            if (line === null) inputExhausted = true; else output.echo(line + '\n');
            return line;
        },
        host: options.host ? hostFunctions(output) : {},
    });
    const elapsedMs = performance.now() - started;
    output.flush();
    const result = { ...base, status: r.status, elapsedMs, inputExhausted, line: r.line ?? -1 };
    if (r.status === 'ok') {
        if (r.value !== null && r.value !== undefined) {
            result.value = r.text;
            result.valueType = r.type ?? typeof r.value;
        }
    } else {
        result.message = r.message;
        if (r.status === 'host' && r.error && r.error.name) result.exceptionType = r.error.name;
    }
    return result;
}
