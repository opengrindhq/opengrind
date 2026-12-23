/**
 * @param {string[][]} matrix
 * @return {number}
 */
function maximalRectangle(matrix) {
    const rows = matrix.length;
    const cols = matrix[0].length;
    const heights = new Array(cols).fill(0);
    let best = 0;
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            heights[c] = matrix[r][c] === "1" ? heights[c] + 1 : 0;
        }
        for (let left = 0; left < cols; left++) {
            let low = heights[left];
            for (let right = left; right < cols; right++) {
                low = Math.min(low, heights[right]); // the shortest column caps the run
                const width = right - left + 1;
                const area = low * width;
                best = Math.max(best, area);
            }
        }
    }
    return best;
}
