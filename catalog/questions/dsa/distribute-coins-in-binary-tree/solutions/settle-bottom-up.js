function distributeCoins(root) {
    let moves = 0;
    // The coins this branch sends up. A negative value means it needs coins from above.
    const settle = (node) => {
        if (node === null) return 0;
        const left = settle(node.left);
        const right = settle(node.right);
        moves += Math.abs(left) + Math.abs(right);
        return node.val + left + right - 1;
    };
    settle(root);
    return moves;
}
