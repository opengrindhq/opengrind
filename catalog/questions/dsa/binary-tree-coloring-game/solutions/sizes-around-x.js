function btreeGameWinningMove(root, n, x) {
    const sides = { left: 0, right: 0 };
    const subtreeSize = (node) => {
        if (node === null) return 0;
        const left = subtreeSize(node.left);
        const right = subtreeSize(node.right);
        if (node.val === x) {
            sides.left = left;
            sides.right = right;
        }
        return 1 + left + right;
    };
    subtreeSize(root);
    const above = n - 1 - sides.left - sides.right;
    return Math.max(sides.left, sides.right, above) > Math.floor(n / 2);
}
