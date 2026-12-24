function flattenObject(text) {
    const out = [];
    const prefixes = [];  // one path prefix per open object, ending in a dot below the top
    const isSpace = (c) => c === ' ' || c === '\t' || c === '\n' || c === '\r';
    let key = null;  // the key waiting for its value
    let i = 0;
    const n = text.length;
    while (i < n) {
        const c = text[i];
        let j = i + 1;  // one past the end of the piece that starts at i
        if (c === '{') {
            prefixes.push(prefixes.length ? prefixes[prefixes.length - 1] + key + '.' : '');
            key = null;
        } else if (c === '}') {
            prefixes.pop();
        } else if (c === '"') {
            j = text.indexOf('"', i + 1) + 1;
            if (key === null) {
                key = text.slice(i + 1, j - 1);
            } else {
                out.push(prefixes[prefixes.length - 1] + key + '=' + text.slice(i, j));
                key = null;
            }
        } else if (!isSpace(c) && c !== ',' && c !== ':') {
            // A number, true, false or null runs until the next separator.
            while (j < n && !isSpace(text[j]) && text[j] !== ',' && text[j] !== '}') j++;
            out.push(prefixes[prefixes.length - 1] + key + '=' + text.slice(i, j));
            key = null;
        }
        // Step over the spaces, commas and colons before the next piece.
        i = j;
        while (i < n && (isSpace(text[i]) || text[i] === ',' || text[i] === ':')) i++;
    }
    return out;
}
