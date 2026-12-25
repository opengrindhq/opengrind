function pruneTree(root) {
    // The nodes the latest search looked at.
    const seen = [];

    // Is there a 1 in this subtree? The search stops at the first one it meets.
    function hasOne(node) {
        if (node === null) return false;
        seen.push(node);
        return node.val === 1 || hasOne(node.left) || hasOne(node.right);
    }

    // Returns the node if its subtree holds a 1, otherwise null.
    function prune(node) {
        if (node === null) return null;
        seen.length = 0;
        const found = hasOne(node);
        if (!found) return null;
        node.left = prune(node.left);
        node.right = prune(node.right);
        return node;
    }

    return prune(root);
}
