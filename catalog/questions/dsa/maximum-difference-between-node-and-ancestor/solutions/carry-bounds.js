function maxAncestorDiff(root) {
    let best = 0;
    // Each entry: a node, and the smallest and largest value on the path above it, counting the node itself.
    const stack = [[root, root.val, root.val]];
    while (stack.length > 0) {
        const [node, low, high] = stack.pop();
        best = Math.max(best, node.val - low, high - node.val);
        const nlow = Math.min(low, node.val), nhigh = Math.max(high, node.val);
        if (node.left !== null) stack.push([node.left, nlow, nhigh]);
        if (node.right !== null) stack.push([node.right, nlow, nhigh]);
    }
    return best;
}
