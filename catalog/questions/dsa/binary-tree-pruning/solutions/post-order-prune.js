function pruneTree(root) {
    // Returns the node if it stays, otherwise null. Both children are settled first.
    function prune(node) {
        if (node === null) return null;
        node.left = prune(node.left);
        node.right = prune(node.right);
        const keep = node.val === 1 || node.left !== null || node.right !== null;
        return keep ? node : null;
    }

    return prune(root);
}
