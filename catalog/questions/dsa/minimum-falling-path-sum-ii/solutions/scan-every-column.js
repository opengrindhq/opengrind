/**
 * @param {number[][]} grid
 * @return {number}
 */
function minFallingPathSum(grid) {
    const n = grid.length;
    let above = new Array(n).fill(0);  // the smallest sum of a path ending at each cell of the row above
    for (let r = 0; r < n; r++) {
        const sums = [];
        for (let j = 0; j < n; j++) {
            // The smallest sum above, in any column but this one. A one-cell grid has no other column.
            let fromCol = j === 0 ? n - 1 : 0;
            for (let k = 0; k < n; k++) {
                if (k !== j && above[k] < above[fromCol]) fromCol = k;
            }
            const total = grid[r][j] + above[fromCol];
            sums.push(total);
        }
        above = sums;
    }
    const answer = Math.min(...above);
    return answer;
}
