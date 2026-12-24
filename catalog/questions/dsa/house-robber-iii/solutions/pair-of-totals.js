function rob(root) {
    // Returns [most gold from this subtree with this chest opened, most with it skipped].
    const visit = (node) => {
        if (node == null) return [0, 0];
        const [openedLeft, skippedLeft] = visit(node.left);
        const [openedRight, skippedRight] = visit(node.right);
        const opened = node.val + skippedLeft + skippedRight;
        const bestLeft = Math.max(openedLeft, skippedLeft);
        const bestRight = Math.max(openedRight, skippedRight);
        const skipped = bestLeft + bestRight;
        return [opened, skipped];
    };
    const totals = visit(root);
    return Math.max(...totals);
}
