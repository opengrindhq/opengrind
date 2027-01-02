/**
 * @param {number[][]} grid
 * @param {number} k
 * @return {number}
 */
function countPathsWithXorValue(grid, k) {
    const MOD = 1000000007;
    const VALUES = 16; // every number is below 16, so every XOR is too
    const m = grid.length;
    const n = grid[0].length;
    const none = new Array(VALUES).fill(0); // what a missing neighbour sends: no paths for any value
    let above = new Array(n).fill(none); // for each column, the counts of the cell in the row above
    for (let i = 0; i < m; i++) {
        const row = [];
        let left = none;
        for (let j = 0; j < n; j++) {
            const number = grid[i][j];
            const counts = new Array(VALUES).fill(0);
            if (i === 0 && j === 0) {
                counts[number] = 1; // one path so far: the first cell alone
            } else {
                for (let x = 0; x < VALUES; x++) {
                    // A path worth x here was worth `before` until this cell's number was XORed in.
                    const before = x ^ number;
                    const fromAbove = above[j][before];
                    const fromLeft = left[before];
                    counts[x] = (fromAbove + fromLeft) % MOD;
                }
            }
            row.push(counts);
            left = counts;
        }
        above = row;
    }
    return above[n - 1][k];
}
