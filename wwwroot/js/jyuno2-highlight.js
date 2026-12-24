// Jyuno 2.0 프리뷰 문법 강조 (next 분기의 Language/README.md 기준)
// 1.x 강조(jyuno-highlight.js)와 같은 tok-* 클래스를 씁니다. 여러 줄 주석(/* */)이 있으므로 코드 전체를 한번에 나눕니다.

const keywords = new Set(['using', 'import', 'namespace', 'class', 'struct', 'interface', 'enum', 'auto', 'const', 'constexpr', 'void',
    'if', 'else', 'switch', 'while', 'repeat', 'for', 'in', 'break', 'continue', 'return', 'try', 'catch', 'finally', 'throw',
    'ttl', 'yield', 'lock', 'this', 'base', 'operator', 'private', 'get', 'set']);
const constants = new Set(['null', 'true', 'false']);
const types = new Set(['sbyte', 'byte', 'short', 'ushort', 'int', 'uint', 'long', 'ulong', 'float', 'double', 'decimal', 'char', 'bool',
    'string', 'object', 'bigint', 'List', 'Dictionary', 'HashSet', 'Queue', 'Stack', 'PriorityQueue', 'Func', 'Action', 'KeyValuePair',
    'DateTime', 'TimeSpan', 'Stopwatch', 'JsonValue', 'StringBuilder', 'Random', 'Error', 'Tuple']);
// 라이브러리 네임스페이스: 'Console.WriteLine'처럼 뒤에 점이 오면 함수로 칠함
const libraries = new Set(['Jyuno', 'Console', 'Math', 'String', 'Char', 'Convert', 'List', 'Array', 'Dictionary', 'HashSet', 'Queue',
    'Stack', 'PriorityQueue', 'Tuple', 'BigInt', 'Json', 'DateTime', 'TimeSpan', 'Stopwatch', 'StringBuilder', 'Base64', 'Hash', 'Random', 'Guid',
    'Thread', 'Threading']);
// 바로 쓰는 라이브러리 함수 (using Jyuno 뒤의 짧은 이름)
const functions = new Set(['Add', 'Sub', 'Wait', 'Thread']);
// 이 사이트(호스트)가 넣은 이름
const hostNames = new Set(['Game']);
const operators = ['<<=', '>>=', '??=', '::', '=>', '->', '?.', '==', '!=', '<=', '>=', '&&', '||', '<<', '>>', '??',
    '+=', '-=', '*=', '/=', '%=', '&=', '|=', '^=', '+', '-', '*', '/', '%', '&', '|', '^', '!', '~', '<', '>', '?', '=', ':', ',', ';', '.'];

function escape(text) {
    return text.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;');
}

const isDigit = (c) => c >= '0' && c <= '9';
const isNameStart = (c) => /[\p{L}_]/u.test(c);
const isNamePart = (c) => /[\p{L}\p{N}_]/u.test(c);

function span(type, text) {
    return type ? `<span class="tok-${type}">${escape(text)}</span>` : escape(text);
}

/** 코드를 줄마다 HTML로 바꿈. 여러 줄 주석은 줄을 넘어 이어짐 */
export function highlightLines(code) {
    const lines = code.split('\n');
    const out = [];
    let inComment = false;
    for (const line of lines) {
        let html = '';
        let i = 0;
        let prevWord = null;   // 바로 앞의 이름 (점 뒤의 멤버를 함수로 칠할지)
        while (i < line.length) {
            const c = line[i];
            if (inComment) {
                const end = line.indexOf('*/', i);
                const stop = end < 0 ? line.length : end + 2;
                html += span('comment', line.slice(i, stop));
                i = stop;
                if (end >= 0) inComment = false;
                continue;
            }
            if (c === ' ' || c === '\t') {
                let j = i;
                while (j < line.length && (line[j] === ' ' || line[j] === '\t')) j++;
                html += line.slice(i, j);
                i = j;
                continue;
            }
            if (c === '/' && line[i + 1] === '/') {
                html += span('comment', line.slice(i));
                break;
            }
            if (c === '/' && line[i + 1] === '*') {
                inComment = true;
                html += span('comment', '/*');
                i += 2;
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
                html += span(closed ? 'str' : 'str tok-bad', line.slice(i, j));
                i = j;
                prevWord = null;
                continue;
            }
            if (isDigit(c)) {
                const m = line.slice(i).match(/^(0[xX][0-9a-fA-F_]+|0[bB][01_]+|[0-9][0-9_]*(\.[0-9][0-9_]*)?([eE][+-]?[0-9]+)?)([uU][lL]?|[lL][uU]?|[nfdmFDM])?/);
                html += span('num', m[0]);
                i += m[0].length;
                prevWord = null;
                continue;
            }
            if (isNameStart(c)) {
                let j = i + 1;
                while (j < line.length && isNamePart(line[j])) j++;
                const word = line.slice(i, j);
                const before = line[i - 1];
                const dotted = before === '.';
                const followedByDot = line[j] === '.' && isNameStart(line[j + 1] ?? '');
                let type = null;
                if (before === ':' && line[i - 2] !== ':') type = 'ref';                            // :F 함수 값
                else if (!dotted && keywords.has(word)) type = 'kw';
                else if (!dotted && constants.has(word)) type = 'const';
                else if (!dotted && hostNames.has(word) && followedByDot) type = 'host';
                else if (dotted && prevWord && hostNames.has(prevWord)) type = 'host';
                else if (!dotted && libraries.has(word) && followedByDot) type = 'fn';
                else if (dotted && prevWord && (libraries.has(prevWord) || prevWord === 'Jyuno')) type = 'fn';
                else if (!dotted && types.has(word)) type = 'type';
                // 'Add = "+"'처럼 이름을 새로 정하는 곳(enum의 멤버, 변수)은 라이브러리 함수가 아님
                else if (!dotted && functions.has(word) && !/^\s*=(?![=>])/.test(line.slice(j))) type = 'fn';
                html += span(type, word);
                prevWord = word;
                i = j;
                continue;
            }
            const op = operators.find((o) => line.startsWith(o, i));
            if (op) {
                // ':'는 함수 값 표시라서 뒤의 이름과 함께 칠함
                html += span(op === ':' && isNameStart(line[i + 1] ?? '') ? 'ref' : op === '.' || op === ',' || op === ';' ? 'paren' : 'op', op);
                i += op.length;
                if (op !== '.') prevWord = null;
                continue;
            }
            html += span(c === '(' || c === ')' || c === '[' || c === ']' || c === '{' || c === '}' ? 'paren' : null, c);
            prevWord = null;
            i++;
        }
        out.push(html);
    }
    return out;
}

export function highlight(code) {
    return highlightLines(code).join('\n');
}
