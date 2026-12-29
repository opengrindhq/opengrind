function replaceWithDepth(nodes) {
    const out = nodes.slice();
    // Queue items are [slot of a real node, its depth]. Real nodes are queued in list order.
    const queue = [[0, 0]];
    let head = 0;
    let nextSlot = 1;
    while (head < queue.length) {
        const [pos, depth] = queue[head++];
        out[pos] = depth;
        // The next two unused slots belong to this node.
        const left = nextSlot, right = nextSlot + 1;
        nextSlot += 2;
        const childDepth = depth + 1;
        for (const slot of [left, right]) {
            if (slot < nodes.length && nodes[slot] !== -1) {
                queue.push([slot, childDepth]);
            }
        }
    }
    return out;
}
