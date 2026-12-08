function clean(text) {
    let out = '';
    for (const c of text) {
        if (c !== ' ' && c !== '"') out += c;
    }
    return out;
}

function parse(s) {
    const out = new Map();
    const body = s.slice(s.indexOf('{') + 1, s.lastIndexOf('}'));
    for (const part of body.split(',')) {
        const colon = part.indexOf(':');
        if (colon < 0) continue;
        out.set(clean(part.slice(0, colon)), parseInt(clean(part.slice(colon + 1)), 10));
    }
    return out;
}

function jsonDiff(a, b) {
    const x = parse(a);
    const y = parse(b);
    const out = [];
    for (const [key, value] of x) {
        if (y.has(key) && y.get(key) !== value) out.push(key);
    }
    return out.sort();
}
