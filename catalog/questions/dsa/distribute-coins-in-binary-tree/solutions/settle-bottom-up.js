function distributeCoins(root) {
    let moves = 0;
    // The coins this branch sends up. A negative value means it needs coins from above.
    const settle = (node) => {
        if (node === null) return 0;
        const left = settle(node.left);
        const right = settle(node.right);
        const leftMoves = Math.abs(left);
        const rightMoves = Math.abs(right);
        moves += leftMoves + rightMoves;
        const surplus = node.val + left + right - 1;
        return surplus;
    };
    settle(root);
    return moves;
}
