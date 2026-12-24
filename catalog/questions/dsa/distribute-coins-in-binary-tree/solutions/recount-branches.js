function distributeCoins(root) {
    let moves = 0;

    // Coins and nodes in the branch hanging from node, node included.
    const branch = (node) => {
        if (node === null) return [0, 0];
        const [coinsL, nodesL] = branch(node.left);
        const [coinsR, nodesR] = branch(node.right);
        return [node.val + coinsL + coinsR, 1 + nodesL + nodesR];
    };

    // Price the edge above each child, then go down into that child.
    const visit = (node) => {
        if (node === null) return;
        for (const child of [node.left, node.right]) {
            if (child !== null) {
                const [coins, nodes] = branch(child);
                const gap = Math.abs(coins - nodes);
                moves += gap;
                visit(child);
            }
        }
    };

    visit(root);
    return moves;
}
