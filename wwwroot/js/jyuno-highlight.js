// Jyuno 문법 강조 (Jyuno의 토크나이저와 같은 규칙으로 한 줄씩 나눔)

export const keywords = new Set(['if', 'else', 'end', 'while', 'repeat', 'for', 'break', 'goto', 'func', 'param', 'endfunc', 'return', 'local', 'struct', 'endstruct',
    'ttl', 'endttl', 'try', 'catch', 'tried', 'throw']);
const constants = new Set(['null', 'true', 'false', 'math.pi', 'math.tau', 'math.nan', 'path.sep', 'path.altsep', 'path.pathsep', 'path.volsep',
    'datetime.min', 'datetime.max', 'datetime.unixepoch', 'timespan.zero', 'timespan.min', 'timespan.max']);
// 기호: 이름을 끊는 글자 중 연산자가 아닌 것
const prefixes = new Set([':', '[', ']', '@', '=', '(', ')']);
// 연산자에 쓰이는 글자 (Jyuno 1.6.0부터, 이 글자들도 이름을 끊음)
const operatorChars = new Set(['+', '-', '*', '/', '%', '&', '|', '^', '!', '~', '<', '>', '?', '=']);
// 연산자 기호 (긴 것부터 찾음)
const operators = ['<<=', '>>=', '??=',
    '==', '!=', '<=', '>=', '&&', '||', '<<', '>>', '??',
    '+=', '-=', '*=', '/=', '%=', '&=', '|=', '^=',
    '+', '-', '*', '/', '%', '&', '|', '^', '!', '~', '<', '>', '?'];

export const builtins = new Set([
    'int', 'double', 'string', 'bool', 'add', 'sub', 'mul', 'div', 'mod', 'equal',
    'less', 'greater', 'and', 'or', 'not', 'array', 'list', 'length',
    'console.write', 'console.writeline', 'console.readline', 'console.read', 'console.clear', 'console.title',
    'math.abs', 'math.sin', 'math.cos', 'math.tan', 'math.pow', 'math.log', 'math.log2', 'math.random', 'math.csprng',
    ...['array', 'list'].flatMap((kind) => ['sort', 'reverse', 'shuffle', 'contains', 'indexof', 'slice', 'join', 'new',
        'copy', 'lastindexof', 'count', 'distinct', 'binary_search', 'fill', 'min', 'max', 'sum', 'range', 'map', 'filter'].map((name) => `${kind}.${name}`)),
    'list.push', 'list.pop', 'list.insert', 'list.removeat', 'list.remove', 'list.clear',
    ...['concat', 'join', 'format', 'compare', 'equals', 'isnullorempty', 'isnullorwhitespace', 'indexof', 'lastindexof', 'contains',
        'startswith', 'endswith', 'replace', 'substring', 'insert', 'remove', 'toupper', 'tolower', 'trim', 'trimstart', 'trimend',
        'padleft', 'padright', 'split', 'tochararray', 'charcode', 'fromcharcode'].map((name) => `string.${name}`),
    // File (경로 명령어와 대부분의 파일 명령어는 Jyuno 1.7.1부터)
    ...['exist', 'read', 'write', 'remove', 'append', 'readlines', 'writelines', 'appendlines', 'readbytes', 'writebytes', 'appendbytes',
        'copy', 'move', 'replace', 'size', 'touch', 'createdtime', 'modifiedtime', 'accessedtime', 'isreadonly', 'setreadonly'].map((name) => `file.${name}`),
    ...['now', 'cd', 'exist', 'create', 'remove', 'files', 'list', 'entries', 'move', 'copy', 'parent', 'root', 'isempty',
        'createdtime', 'modifiedtime', 'accessedtime'].map((name) => `directory.${name}`),
    ...['combine', 'join', 'filename', 'filenamewithoutext', 'extension', 'directory', 'root', 'full', 'relative', 'changeext',
        'hasext', 'isrooted', 'isfullyqualified', 'endsinsep', 'trimsep', 'temp', 'tempfile', 'randomname'].map((name) => `path.${name}`),
    // Runtime (Jyuno 1.8.0부터)
    'runtime.load', 'runtime.exit', 'runtime.memorylimit', 'runtime.interpreters', 'interpret',
    // DateTime (Jyuno 1.9.0부터)
    'datetime', 'datetime.now', 'datetime.utcnow', 'datetime.today', 'datetime.parse', 'datetime.tryparse',
    'datetime.fromunixtimeseconds', 'datetime.fromunixtimemilliseconds', 'datetime.isleapyear', 'datetime.daysinmonth',
    'timespan', 'timespan.parse', 'timespan.tryparse',
    ...['days', 'hours', 'minutes', 'seconds', 'milliseconds', 'ticks'].map((unit) => `timespan.from${unit}`),
]);

export const hostFunctions = new Set(['random', 'time.now', 'text.at', 'text.upper']);

function escape(text) {
    return text.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;');
}

const isDigit = (c) => c >= '0' && c <= '9';

// i 위치의 글자가 값(이름, 숫자, 문자열, ')') 바로 뒤에 붙어 있는지 ('a-1', '(x)-1'의 '-'는 뺄셈)
function afterValue(line, i) {
    if (i === 0) return false;
    const before = line[i - 1];
    if (before === ')') return true;
    return before !== ' ' && before !== '\t' && !prefixes.has(before) && !operatorChars.has(before);
}

/** 한 줄을 [{type, text}] 토큰 목록으로 나눔 (공백도 그대로 보존) */
export function tokenizeLine(line) {
    const tokens = [];
    let i = 0;
    let first = true;
    while (i < line.length) {
        const c = line[i];
        if (c === ' ' || c === '\t') {
            let j = i;
            while (j < line.length && (line[j] === ' ' || line[j] === '\t')) j++;
            tokens.push({ type: 'ws', text: line.slice(i, j) });
            i = j;
            continue;
        }
        // 숫자 (숫자 바로 앞에 붙은 '-'는 음수 부호, 단 값 바로 뒤라면 뺄셈)
        if (isDigit(c) || (c === '-' && isDigit(line[i + 1] ?? '') && !afterValue(line, i))) {
            let j = i + 1;
            while (j < line.length && isDigit(line[j])) j++;
            if (line[j] === '.') {
                j++;
                while (j < line.length && isDigit(line[j])) j++;
            }
            tokens.push({ type: 'num', text: line.slice(i, j) });
            i = j;
            first = false;
            continue;
        }
        if (c === '"' || c === "'") {
            let j = i + 1;
            let closed = false;
            while (j < line.length) {
                if (line[j] === '\\') { j += 2; continue; }
                if (line[j] === c) { closed = true; j++; break; }
                j++;
            }
            j = Math.min(j, line.length);
            tokens.push({ type: closed ? 'str' : 'str bad', text: line.slice(i, j) });
            i = j;
            first = false;
            continue;
        }
        // 주석: '//'부터 줄 끝까지
        if (c === '/' && line[i + 1] === '/') {
            tokens.push({ type: 'comment', text: line.slice(i) });
            break;
        }
        // 연산자 (긴 기호부터, '='만 있다면 대입/삭제 기호)
        if (operatorChars.has(c)) {
            const op = operators.find((o) => line.startsWith(o, i));
            if (op) {
                tokens.push({ type: 'op', text: op });
                i += op.length;
                first = false;
                continue;
            }
        }
        if (prefixes.has(c)) {
            // @이름: 호출하지 않고 함수 값을 읽음 (Jyuno 1.10.0부터)
            const next = line[i + 1] ?? ' ';
            const reference = c === '@' && next !== ' ' && next !== '\t' && !prefixes.has(next) && !operatorChars.has(next) && next !== '"' && next !== "'" && !isDigit(next);
            tokens.push({ type: c === '(' || c === ')' ? 'paren' : reference ? 'ref' : 'op', text: c });
            i++;
            first = false;
            continue;
        }
        let j = i;
        while (j < line.length && !prefixes.has(line[j]) && !operatorChars.has(line[j]) && line[j] !== ' ' && line[j] !== '\t' && line[j] !== '"' && line[j] !== "'") j++;
        const word = line.slice(i, j);
        let type = 'name';
        if (first && keywords.has(word)) type = 'kw';
        else if (constants.has(word)) type = 'const';
        else if (builtins.has(word)) type = 'fn';
        else if (hostFunctions.has(word)) type = 'host';
        // 레이블 (이름:)
        if (first && line.slice(j).trimStart().startsWith(':') && type === 'name') type = 'label';
        tokens.push({ type, text: word });
        i = j;
        first = false;
    }
    return tokens;
}

export function highlightLine(line) {
    let html = '';
    for (const t of tokenizeLine(line)) {
        if (t.type === 'ws' || t.type === 'name') html += escape(t.text);
        else html += `<span class="tok-${t.type.replace(' ', ' tok-')}">${escape(t.text)}</span>`;
    }
    return html;
}

export function highlight(code) {
    return code.split('\n').map(highlightLine);
}
