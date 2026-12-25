function splitTop(body) {
    const parts = [];
    let depth = 0;
    let start = 0;
    for (let i = 0; i < body.length; i++) {
        const ch = body[i];
        if (ch === '[') {
            depth++;
        } else if (ch === ']') {
            depth--;
        } else if (ch === ',' && depth === 0) {
            parts.push(body.slice(start, i));
            start = i + 1;
        }
    }
    parts.push(body.slice(start));
    return parts;
}

function deserialize(s) {
    if (s[0] !== '[') return new NestedInteger(parseInt(s, 10));
    const result = new NestedInteger();
    const body = s.slice(1, -1);
    if (body !== '') {
        for (const part of splitTop(body)) result.add(deserialize(part));
    }
    return result;
}
