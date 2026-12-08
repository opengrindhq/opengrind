function prettyPrint(text) {
    const lines = [];
    let depth = 0;
    let pending = '';
    for (const ch of text) {
        if (ch === '{' || ch === '[') {
            lines.push('    '.repeat(depth) + pending + ch);
            depth++;
            pending = '';
        } else if (ch === '}' || ch === ']') {
            if (pending) lines.push('    '.repeat(depth) + pending);
            depth--;
            pending = ch;
        } else if (ch === ',') {
            lines.push('    '.repeat(depth) + pending + ',');
            pending = '';
        } else {
            pending += ch;
        }
    }
    if (pending) lines.push('    '.repeat(depth) + pending);
    return lines;
}
