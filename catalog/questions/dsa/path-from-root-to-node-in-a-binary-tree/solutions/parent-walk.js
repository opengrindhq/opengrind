function pathToNode(levels, x) {
    const parent = new Map();
    parent.set(levels[0], -1); // the root has no parent
    const queue = [levels[0]];
    let head = 0;
    let idx = 1;
    while (head < queue.length) {
        const node = queue[head++];
        const left = levels[idx]; // the next unread pair is this node's
        const right = levels[idx + 1];
        for (const child of [left, right]) {
            if (child !== -1) {
                parent.set(child, node);
                queue.push(child);
            }
        }
        idx += 2;
    }
    const path = [];
    for (let current = x; current !== -1; current = parent.get(current)) {
        path.push(current);
    }
    path.reverse(); // collected from x up, wanted from the root down
    return path;
}
