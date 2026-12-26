/**
 * @param {number[][]} grid
 * @return {number[][]}
 */
function largestLocal(grid) {
    const n = grid.length;
    const res = Array.from({ length: n - 2 }, () => new Array(n - 2).fill(0));
    for (let r = 0; r < n - 2; r++) {
        for (let c = 0; c < n - 2; c++) {
            const cells = [];
            for (let dr = 0; dr < 3; dr++) {
                for (let dc = 0; dc < 3; dc++) {
                    cells.push(grid[r + dr][c + dc]);
                }
            }
            cells.sort((a, b) => a - b);
            res[r][c] = cells[cells.length - 1];
        }
    }
    return res;
}
