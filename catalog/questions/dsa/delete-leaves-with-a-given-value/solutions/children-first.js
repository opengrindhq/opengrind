function removeLeafNodes(root, target) {
    if (!root) return null;
    // Each node comes before its descendants in this list, so walking it backwards judges children first.
    const order = [], stack = [root];
    while (stack.length > 0) {
        const node = stack.pop();
        order.push(node);
        if (node.left) stack.push(node.left);
        if (node.right) stack.push(node.right);
    }
    const gone = new Set();
    for (let i = order.length - 1; i >= 0; i--) {
        const node = order[i];
        if (node.left && gone.has(node.left)) node.left = null;
        if (node.right && gone.has(node.right)) node.right = null;
        if (!node.left && !node.right && node.val === target) gone.add(node);
    }
    return gone.has(root) ? null : root;
}
