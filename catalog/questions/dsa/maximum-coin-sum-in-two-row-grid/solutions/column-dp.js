function maxCoins(grid) {
    let free = 0, busy = 0;
    for (let j = 0; j < grid[0].length; j++) {
        const best = Math.max(grid[0][j], grid[1][j]);
        const nextFree = Math.max(free, busy);
        busy = free + best;
        free = nextFree;
    }
    return Math.max(free, busy);
}
