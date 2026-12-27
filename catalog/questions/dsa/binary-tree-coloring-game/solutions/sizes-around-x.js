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
        const size = 1 + left + right;
        return size;
    };
    subtreeSize(root);
    // Whatever is not x and not below x is in the third piece.
    const above = n - 1 - sides.left - sides.right;
    const biggest = Math.max(sides.left, sides.right, above);
    return biggest > Math.floor(n / 2);
}
