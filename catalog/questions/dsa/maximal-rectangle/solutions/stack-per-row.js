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
        const stack = []; // columns still open; their heights rise from bottom to top
        for (let i = 0; i <= cols; i++) {
            const h = i < cols ? heights[i] : 0; // past the last column, 0 closes the rest
            while (stack.length > 0 && heights[stack[stack.length - 1]] >= h) {
                const col = stack.pop();
                const height = heights[col];
                const left = stack.length === 0 ? 0 : stack[stack.length - 1] + 1;
                const right = i - 1;
                const width = right - left + 1;
                const area = height * width;
                best = Math.max(best, area);
            }
            stack.push(i);
        }
    }
    return best;
}
