function isDeadEnd(root) {
    // Each entry is a node and the range of values that fit in its place: low to high, both included.
    // Positive values start at 1 and have no upper limit.
    const stack = root != null ? [[root, 1, Infinity]] : [];
    while (stack.length > 0) {
        const [node, low, high] = stack.pop();
        if (node.left == null && node.right == null) {
            // Only the leaf's own value fits here, so nothing is left for a child.
            if (low === high) return true;
        }
        // Going left ends the range just below this value; going right starts it just above.
        if (node.left != null) stack.push([node.left, low, node.val - 1]);
        if (node.right != null) stack.push([node.right, node.val + 1, high]);
    }
    return false;
}
