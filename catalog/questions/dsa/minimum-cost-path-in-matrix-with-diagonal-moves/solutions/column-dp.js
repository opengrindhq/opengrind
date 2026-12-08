function minPathCost(grid) {
    const n = grid.length, m = grid[0].length;
    let best = new Array(n).fill(Infinity);
    best[n - 1] = grid[n - 1][0];
    for (let c = 1; c < m; c++) {
        const next = new Array(n).fill(Infinity);
        for (let r = 0; r < n; r++) {
            let cheapest = Infinity;
            for (let pr = r - 1; pr <= r + 1; pr++) {
                if (pr >= 0 && pr < n) cheapest = Math.min(cheapest, best[pr]);
            }
            next[r] = cheapest + grid[r][c];
        }
        best = next;
    }
    return best[n - 1];
}
