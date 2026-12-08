function pathSum(root, targetSum) {
    const counts = new Map([[0, 1]]);
    const visit = (node, above) => {
        if (!node) {
            return 0;
        }
        const total = above + node.val;
        let found = counts.get(total - targetSum) || 0;
        counts.set(total, (counts.get(total) || 0) + 1);
        found += visit(node.left, total);
        found += visit(node.right, total);
        counts.set(total, counts.get(total) - 1);
        return found;
    };
    return visit(root, 0);
}
