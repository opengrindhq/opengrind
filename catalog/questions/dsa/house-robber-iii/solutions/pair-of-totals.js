function rob(root) {
    // Returns [best total with this chest opened, best total with it skipped].
    const visit = (node) => {
        if (node == null) return [0, 0];
        const [takenLeft, skippedLeft] = visit(node.left);
        const [takenRight, skippedRight] = visit(node.right);
        const taken = node.val + skippedLeft + skippedRight;
        const skipped = Math.max(takenLeft, skippedLeft) + Math.max(takenRight, skippedRight);
        return [taken, skipped];
    };
    const [taken, skipped] = visit(root);
    return Math.max(taken, skipped);
}
