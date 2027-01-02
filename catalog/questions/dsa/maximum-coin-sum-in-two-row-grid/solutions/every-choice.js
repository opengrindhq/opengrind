function maxCoins(grid) {
    // The best total from column 0 up to and including this column.
    function bestTo(column) {
        if (column < 0) {
            return 0;
        }
        const coin = Math.max(grid[0][column], grid[1][column]);
        const empty = bestTo(column - 1);
        const before = bestTo(column - 2);  // a coin here rules out the column before
        const taken = before + coin;
        const best = Math.max(empty, taken);
        return best;
    }

    return bestTo(grid[0].length - 1);
}
