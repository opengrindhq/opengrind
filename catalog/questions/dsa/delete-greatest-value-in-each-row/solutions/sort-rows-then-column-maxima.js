/**
 * @param {number[][]} grid
 * @return {number}
 */
function deleteGreatestValue(grid) {
    const rows = grid.map((row) => [...row].sort((a, b) => a - b));
    const n = rows[0].length;
    let total = 0;
    for (let j = n - 1; j >= 0; j--) {
        let best = 0;
        for (const row of rows) {
            best = Math.max(best, row[j]);
        }
        total += best;
    }
    return total;
}
