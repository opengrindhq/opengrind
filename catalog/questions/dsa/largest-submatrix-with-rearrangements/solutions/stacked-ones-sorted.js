/**
 * @param {number[][]} matrix
 * @return {number}
 */
function largestSubmatrix(matrix) {
    const n = matrix[0].length;
    // heights[j]: how many 1s stack up in column j, ending at the current row.
    const heights = new Array(n).fill(0);
    let best = 0;
    for (const row of matrix) {
        for (let j = 0; j < n; j++) heights[j] = row[j] === 1 ? heights[j] + 1 : 0;
        const sorted = [...heights].sort((a, b) => b - a);
        for (let rank = 1; rank <= n; rank++) best = Math.max(best, sorted[rank - 1] * rank);
    }
    return best;
}
