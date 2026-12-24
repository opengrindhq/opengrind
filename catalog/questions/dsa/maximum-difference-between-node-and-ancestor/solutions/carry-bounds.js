function maxAncestorDiff(root) {
    let best = 0;
    // Each entry: a node, and the smallest and largest value above it. Nothing is above the root, so it gets its own.
    const stack = [[root, root.val, root.val]];
    while (stack.length > 0) {
        const [node, low, high] = stack.pop();
        const over = node.val - low;
        const under = high - node.val;
        const gap = Math.max(over, under);
        best = Math.max(best, gap);
        // This node is above its children, so it counts for them.
        const nextLow = Math.min(low, node.val);
        const nextHigh = Math.max(high, node.val);
        if (node.left !== null) stack.push([node.left, nextLow, nextHigh]);
        if (node.right !== null) stack.push([node.right, nextLow, nextHigh]);
    }
    return best;
}
