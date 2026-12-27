/**
 * @param {number[][]} matrix
 * @return {number}
 */
function largestSubmatrix(matrix) {
    const rows = matrix.length;
    const cols = matrix[0].length;
    const heights = new Array(cols).fill(0); // how many 1s stand in each column, straight up from the current row
    let best = 0;
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            heights[c] = matrix[r][c] === 1 ? heights[c] + 1 : 0;
        }
        const tallest = [...heights].sort((a, b) => b - a); // a copy, so each height stays with its column
        for (let width = 1; width <= cols; width++) {
            const height = tallest[width - 1]; // the shortest of the first `width` columns
            const area = height * width;
            best = Math.max(best, area);
        }
    }
    return best;
}
