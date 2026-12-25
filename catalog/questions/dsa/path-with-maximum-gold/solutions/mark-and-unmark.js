/**
 * @param {number[][]} grid
 * @return {number}
 */
function getMaximumGold(grid) {
    const rows = grid.length;
    const cols = grid[0].length;
    const visited = Array.from({ length: rows }, () => new Array(cols).fill(false));

    // The most gold a walk can collect from (r, c) onward. The cell is marked while its branch
    // is explored, then unmarked so other routes can use it.
    function bestFrom(r, c, gold) {
        visited[r][c] = true;
        let best = 0;
        const steps = [[1, 0], [-1, 0], [0, 1], [0, -1]];
        for (const [dr, dc] of steps) {
            const nr = r + dr, nc = c + dc;
            if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && grid[nr][nc] > 0 && !visited[nr][nc]) {
                best = Math.max(best, bestFrom(nr, nc, grid[nr][nc]));
            }
        }
        visited[r][c] = false;
        return gold + best;
    }

    let answer = 0;
    for (let row = 0; row < rows; row++) {
        for (let col = 0; col < cols; col++) {
            if (grid[row][col] > 0) {
                const total = bestFrom(row, col, grid[row][col]);
                answer = Math.max(answer, total);
            }
        }
    }
    return answer;
}
