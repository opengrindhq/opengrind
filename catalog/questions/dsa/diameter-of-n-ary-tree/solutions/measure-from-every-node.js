function diameter(root) {
    const nodes = [];
    const adjacent = new Map([[root, []]]);
    const stack = [root];
    while (stack.length > 0) {
        const node = stack.pop();
        nodes.push(node);
        for (const child of node.children) {
            adjacent.set(child, [node]);
            adjacent.get(node).push(child);
            stack.push(child);
        }
    }
    let best = 0;
    for (const start of nodes) {
        const dist = new Map([[start, 0]]);
        const queue = [start];
        // far: the edges from start to the node farthest from it.
        let far = 0;
        for (let head = 0; head < queue.length; head++) {
            const current = queue[head];
            far = Math.max(far, dist.get(current));
            for (const nxt of adjacent.get(current)) {
                if (!dist.has(nxt)) {
                    dist.set(nxt, dist.get(current) + 1);
                    queue.push(nxt);
                }
            }
        }
        best = Math.max(best, far);
    }
    return best;
}
