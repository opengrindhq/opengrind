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

function writeObject(obj) {
    const keys = [...obj.keys()].filter(k => k !== 'id').sort();
    const parts = ['"id": ' + obj.get('id'), ...keys.map(k => '"' + k + '": ' + obj.get(k))];
    return '{' + parts.join(', ') + '}';
}

function mergeObjectsById(first, second) {
    const a = first.map(parseObject);
    const b = second.map(parseObject);
    const used = new Array(b.length).fill(false);
    const out = [];
    for (const x of a) {
        const obj = new Map(x);
        for (let j = 0; j < b.length; j++) {
            const y = b[j];
            if (y.get('id') === x.get('id')) {
                for (const [k, v] of y) obj.set(k, v);
                used[j] = true;
                break;
            }
        }
        out.push(obj);
    }
    for (let j = 0; j < b.length; j++) {
        if (!used[j]) out.push(b[j]);
    }
    out.sort((o, p) => o.get('id') - p.get('id'));
    return out.map(writeObject);
}
