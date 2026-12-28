/**
 * @param {number[][]} grid
 * @param {number} k
 * @return {number}
 */
function numberOfPaths(grid, k) {
    const MOD = 1000000007;
    const m = grid.length;
    const n = grid[0].length;
    const none = new Array(k).fill(0); // what a missing neighbour sends: no routes for any remainder
    let above = new Array(n).fill(none); // for each column, the counts of the cell in the row above
    for (let i = 0; i < m; i++) {
        const row = [];
        let left = none;
        for (let j = 0; j < n; j++) {
            const shift = grid[i][j] % k;
            const counts = new Array(k).fill(0);
            if (i === 0 && j === 0) {
                counts[shift] = 1; // one route so far: the first cell alone
            } else {
                for (let r = 0; r < k; r++) {
                    // A route that leaves r here left `before` until this cell's value was added.
                    const before = (r - shift + k) % k;
                    const fromAbove = above[j][before];
                    const fromLeft = left[before];
                    counts[r] = (fromAbove + fromLeft) % MOD;
                }
            }
            row.push(counts);
            left = counts;
        }
        above = row;
    }
    return above[n - 1][0];
}
