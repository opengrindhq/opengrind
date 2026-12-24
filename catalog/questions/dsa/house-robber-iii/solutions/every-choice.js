function rob(root) {
    const best = (node) => {
        if (node == null) return 0;
        // Open this chest: its children stay shut, so go on from its grandchildren.
        let opened = node.val;
        if (node.left != null) opened += best(node.left.left) + best(node.left.right);
        if (node.right != null) opened += best(node.right.left) + best(node.right.right);
        // Skip this chest: its children are free.
        const skipped = best(node.left) + best(node.right);
        const most = Math.max(opened, skipped);
        return most;
    };
    return best(root);
}
