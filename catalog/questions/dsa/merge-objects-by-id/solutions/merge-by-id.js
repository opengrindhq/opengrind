function parseObject(s) {
    const out = new Map();
    const body = s.slice(1, -1);
    if (body === '') return out;
    for (const part of body.split(', ')) {
        const colon = part.indexOf(': ');
        out.set(part.slice(1, colon - 1), parseInt(part.slice(colon + 2), 10));
    }
    return out;
}

function mergeObjectsById(first, second) {
    const merged = new Map();
    for (const s of first) {
        const obj = parseObject(s);
        merged.set(obj.get('id'), obj);
    }
    for (const s of second) {
        const obj = parseObject(s);
        const id = obj.get('id');
        if (!merged.has(id)) merged.set(id, new Map());
        const into = merged.get(id);
        for (const [k, v] of obj) into.set(k, v);
    }
    const ids = [...merged.keys()].sort((x, y) => x - y);
    return ids.map(id => {
        const obj = merged.get(id);
        const keys = [...obj.keys()].filter(k => k !== 'id').sort();
        const parts = ['"id": ' + id, ...keys.map(k => '"' + k + '": ' + obj.get(k))];
        return '{' + parts.join(', ') + '}';
    });
}
