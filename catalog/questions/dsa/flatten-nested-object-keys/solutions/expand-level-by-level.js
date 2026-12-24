// Reads the object into nested lists of [key, value] pairs; a leaf value is its text.
function parse(text) {
    const isSpace = (c) => c === ' ' || c === '\t' || c === '\n' || c === '\r';
    let root = [];
    const stack = [];
    let key = null;
    let i = 0;
    const n = text.length;
    while (i < n) {
        const c = text[i];
        if (c === '{') {
            const child = [];
            if (stack.length) stack[stack.length - 1].push([key, child]);
            else root = child;
            stack.push(child);
            key = null;
            i++;
        } else if (c === '}') {
            stack.pop();
            i++;
        } else if (isSpace(c) || c === ',' || c === ':') {
            i++;
        } else {
            let j = i + 1;
            if (c === '"') {
                j = text.indexOf('"', i + 1) + 1;
            } else {
                while (j < n && !isSpace(text[j]) && text[j] !== ',' && text[j] !== '}') j++;
            }
            if (key === null) {
                key = text.slice(i + 1, j - 1);
            } else {
                stack[stack.length - 1].push([key, text.slice(i, j)]);
                key = null;
            }
            i = j;
        }
    }
    return root;
}

function flattenObject(text) {
    let entries = parse(text);
    // Each pass opens every object one level, until no object is left.
    while (entries.some(([k, v]) => Array.isArray(v))) {
        const opened = [];
        for (const [k, v] of entries) {
            if (Array.isArray(v)) {
                for (const [ck, cv] of v) opened.push([k + '.' + ck, cv]);
            } else {
                opened.push([k, v]);
            }
        }
        entries = opened;
    }
    return entries.map(([k, v]) => k + '=' + v);
}
