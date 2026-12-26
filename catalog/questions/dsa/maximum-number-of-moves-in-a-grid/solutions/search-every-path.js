/**
 * @param {number[][]} grid
 * @return {number}
 */
function maxMoves(grid) {
    const rows = grid.length, cols = grid[0].length;
    let best = 0;
    for (let start = 0; start < rows; start++) {
        const stack = [[start, 0, 0]];  // [row, column, steps so far]
        while (stack.length > 0) {
            const [r, c, steps] = stack.pop();
            const here = grid[r][c];
            best = Math.max(best, steps);
            if (c + 1 === cols) continue;
            for (let nr = r - 1; nr <= r + 1; nr++) {
                if (nr >= 0 && nr < rows && grid[nr][c + 1] > here) {
                    stack.push([nr, c + 1, steps + 1]);
                }
            }
        }
    }
    return best;
}
