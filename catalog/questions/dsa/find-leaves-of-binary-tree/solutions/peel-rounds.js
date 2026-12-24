function findLeaves(root) {
    const groups = [];
    // Returns what is left of the tree under node: nothing, when node is a leaf.
    function cut(node, leaves) {
        if (!node) return null;
        if (!node.left && !node.right) {
            leaves.push(node.val);
            return null;
        }
        node.left = cut(node.left, leaves);
        node.right = cut(node.right, leaves);
        return node;
    }
    while (root) {
        const leaves = [];
        root = cut(root, leaves);
        groups.push(leaves);
    }
    return groups;
}
