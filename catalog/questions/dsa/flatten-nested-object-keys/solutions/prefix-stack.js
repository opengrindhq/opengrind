function flattenObject(text) {
    const out = [];
    const prefixes = [];  // one path prefix per open object, ending in a dot below the top
    const isSpace = (c) => c === ' ' || c === '\t' || c === '\n' || c === '\r';
    let key = null;
    let i = 0;
    const n = text.length;
    while (i < n) {
        const c = text[i];
        if (c === '{') {
            prefixes.push(prefixes.length ? prefixes[prefixes.length - 1] + key + '.' : '');
            key = null;
            i++;
        } else if (c === '}') {
            prefixes.pop();
            i++;
        } else if (c === '"') {
            const j = text.indexOf('"', i + 1);
            if (key === null) {
                key = text.slice(i + 1, j);
            } else {
                out.push(prefixes[prefixes.length - 1] + key + '=' + text.slice(i, j + 1));
                key = null;
            }
            i = j + 1;
        } else if (isSpace(c) || c === ',' || c === ':') {
            i++;
        } else {
            // A number, true, false or null runs until the next separator.
            let j = i;
            while (j < n && !isSpace(text[j]) && text[j] !== ',' && text[j] !== '}') j++;
            out.push(prefixes[prefixes.length - 1] + key + '=' + text.slice(i, j));
            key = null;
            i = j;
        }
    }
    return out;
}
