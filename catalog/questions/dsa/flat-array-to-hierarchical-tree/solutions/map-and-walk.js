function nestFlat(ids, parentIds) {
    const children = new Map();
    for (let i = 0; i < ids.length; i++) {
        const node = ids[i], parent = parentIds[i];
        if (!children.has(parent)) children.set(parent, []);
        const siblings = children.get(parent);
        siblings.push(node);
    }
    const root = children.get(0)[0];
    const COMMA = -1, CLOSE = -2; // ids are never negative
    const written = [];
    const stack = [root]; // what is still to write, next piece last
    while (stack.length > 0) {
        const item = stack.pop();
        if (item === COMMA) { written.push(','); continue; }
        if (item === CLOSE) { written.push(']'); continue; }
        written.push(String(item));
        const kids = children.get(item);
        if (!kids) continue;
        written.push('[');
        stack.push(CLOSE);
        // Last child first, so the first child ends on top.
        for (let j = kids.length - 1; j >= 0; j--) {
            if (j < kids.length - 1) stack.push(COMMA);
            stack.push(kids[j]);
        }
    }
    return written.join('');
}
