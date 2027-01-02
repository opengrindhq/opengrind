function maxCoins(grid) {
    // empty: the best total when the latest column has no coin; taken: when it has one.
    let empty = 0, taken = 0;
    for (let j = 0; j < grid[0].length; j++) {
        const coin = Math.max(grid[0][j], grid[1][j]);
        const nextEmpty = Math.max(empty, taken);
        taken = empty + coin;
        empty = nextEmpty;
    }
    return Math.max(empty, taken);
}
