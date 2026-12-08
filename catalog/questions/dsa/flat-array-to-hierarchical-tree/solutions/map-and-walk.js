function nestFlat(ids, parentIds) {
    const children = new Map();
    for (let i = 0; i < ids.length; i++) {
        if (!children.has(parentIds[i])) children.set(parentIds[i], []);
        children.get(parentIds[i]).push(ids[i]);
    }
    const COMMA = -1, CLOSE = -2;
    const out = [];
    const stack = [children.get(0)[0]];
    while (stack.length > 0) {
        const item = stack.pop();
        if (item === COMMA) { out.push(','); continue; }
        if (item === CLOSE) { out.push(']'); continue; }
        out.push(String(item));
        const kids = children.get(item);
        if (!kids) continue;
        out.push('[');
        stack.push(CLOSE);
        for (let j = kids.length - 1; j >= 0; j--) {
            if (j < kids.length - 1) stack.push(COMMA);
            stack.push(kids[j]);
        }
    }
    return out.join('');
}
