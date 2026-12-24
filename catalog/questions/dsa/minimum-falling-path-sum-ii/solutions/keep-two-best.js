/**
 * @param {number[][]} grid
 * @return {number}
 */
function minFallingPathSum(grid) {
    const n = grid.length;
    // From the row above: its smallest sum, that sum's column, and the smallest sum in any other column.
    let best = 0, bestCol = -1, runnerUp = 0;
    for (const row of grid) {
        const sums = row.map((cell, j) => cell + (j === bestCol ? runnerUp : best));
        bestCol = 0;
        for (let j = 1; j < n; j++) {
            if (sums[j] < sums[bestCol]) bestCol = j;
        }
        best = sums[bestCol];
        // Start from any other column. A one-cell grid has none, and no row below to need one.
        let runnerCol = bestCol === 0 ? n - 1 : 0;
        for (let j = 0; j < n; j++) {
            if (j !== bestCol && sums[j] < sums[runnerCol]) runnerCol = j;
        }
        runnerUp = sums[runnerCol];
    }
    return best;
}
