/**
 * @param {number[][]} grid
 * @return {number}
 */
function minFallingPathSum(grid) {
    const n = grid.length;
    // Cheapest sum ending in the row above, the column it ends in, and the cheapest one elsewhere.
    let best = 0, bestCol = -1, runnerUp = 0;
    for (const row of grid) {
        const costs = row.map((v, j) => v + (j === bestCol ? runnerUp : best));
        bestCol = 0;
        for (let j = 1; j < n; j++) {
            if (costs[j] < costs[bestCol]) bestCol = j;
        }
        best = costs[bestCol];
        runnerUp = Infinity;
        for (let j = 0; j < n; j++) {
            if (j !== bestCol) runnerUp = Math.min(runnerUp, costs[j]);
        }
    }
    return best;
}
