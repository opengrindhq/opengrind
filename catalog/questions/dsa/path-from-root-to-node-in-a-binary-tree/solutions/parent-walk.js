function pathToNode(levels, x) {
    const parent = new Map();
    parent.set(levels[0], -1);
    const queue = [levels[0]];
    let head = 0;
    let idx = 1;
    while (head < queue.length) {
        const node = queue[head++];
        for (let k = 0; k < 2; k++) {
            const child = levels[idx + k];
            if (child !== -1) {
                parent.set(child, node);
                queue.push(child);
            }
        }
        idx += 2;
    }
    const path = [];
    for (let node = x; node !== -1; node = parent.get(node)) {
        path.push(node);
    }
    path.reverse();
    return path;
}
