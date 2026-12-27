function clean(text) {
    let out = '';
    for (const c of text) {
        if (c !== ' ' && c !== '"') out += c;
    }
    return out;
}

function parse(s) {
    const parts = s.slice(s.indexOf('{') + 1, s.lastIndexOf('}')).split(',');
    const table = new Map();
    for (const part of parts) {
        const colon = part.indexOf(':');
        if (colon < 0) continue;
        const key = clean(part.slice(0, colon));
        const value = parseInt(clean(part.slice(colon + 1)), 10);
        table.set(key, value);
    }
    return table;
}

function jsonDiff(a, b) {
    const x = parse(a);
    const y = parse(b);
    const out = [];
    for (const [key, value] of x) {
        const other = y.get(key);
        if (other !== undefined && other !== value) out.push(key);
    }
    return out.sort();
}
