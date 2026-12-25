function countPairs(root, distance) {
    const adj = new Map();
    const leaves = [];

    function build(node, parent) {
        if (!node) return;
        adj.set(node, []);
        if (parent) {
            adj.get(node).push(parent);
            adj.get(parent).push(node);
        }
        if (!node.left && !node.right) leaves.push(node);
        build(node.left, node);
        build(node.right, node);
    }

    build(root, null);

    const leafSet = new Set(leaves);
    let total = 0;

    for (const leaf of leaves) {
        // found: the other leaves at most distance links from this one.
        const found = [];
        const queue = [[leaf, 0]];
        const visited = new Set([leaf]);
        for (let head = 0; head < queue.length; head++) {
            const [curr, dist] = queue[head];
            if (dist > 0 && leafSet.has(curr)) found.push(curr);
            if (dist < distance) {
                for (const neighbor of adj.get(curr)) {
                    if (!visited.has(neighbor)) {
                        visited.add(neighbor);
                        queue.push([neighbor, dist + 1]);
                    }
                }
            }
        }
        total += found.length;
    }

    // Each pair was found twice, once from each of its leaves.
    return total / 2;
}
