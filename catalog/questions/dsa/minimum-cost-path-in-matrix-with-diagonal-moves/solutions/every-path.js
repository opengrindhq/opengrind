function minPathCost(grid) {
    const n = grid.length, m = grid[0].length;
    const unreached = Infinity; // no path from this cell gets to the end

    // The cheapest cost of a path from this cell to the bottom-right corner.
    function go(r, c) {
        const here = grid[r][c];
        if (c === m - 1) return r === n - 1 ? here : unreached;
        let ahead = unreached;
        for (let nr = r - 1; nr <= r + 1; nr++) {
            if (nr >= 0 && nr < n) ahead = Math.min(ahead, go(nr, c + 1));
        }
        return here + ahead;
    }

    return go(n - 1, 0);
}
