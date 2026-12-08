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
        const stack = [];
        for (let i = 0; i <= cols; i++) {
            const h = i < cols ? heights[i] : 0;
            while (stack.length > 0 && heights[stack[stack.length - 1]] >= h) {
                const top = stack.pop();
                const left = stack.length === 0 ? 0 : stack[stack.length - 1] + 1;
                best = Math.max(best, heights[top] * (i - left));
            }
            stack.push(i);
        }
    }
    return best;
}
