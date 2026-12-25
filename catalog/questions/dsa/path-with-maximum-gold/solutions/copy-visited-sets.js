/**
 * @param {number[][]} grid
 * @return {number}
 */
function getMaximumGold(grid) {
    const rows = grid.length;
    const cols = grid[0].length;

    // The most gold a walk can collect from (r, c) onward, given the cells already used.
    // A cell is kept in the set as one number, r * cols + c.
    function bestFrom(r, c, gold, seen) {
        let best = 0;
        for (const [dr, dc] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) {
            const nr = r + dr, nc = c + dc;
            if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && grid[nr][nc] > 0 && !seen.has(nr * cols + nc)) {
                const copy = new Set(seen);
                copy.add(nr * cols + nc);
                best = Math.max(best, bestFrom(nr, nc, grid[nr][nc], copy));
            }
        }
        return gold + best;
    }

    let answer = 0;
    for (let row = 0; row < rows; row++) {
        for (let col = 0; col < cols; col++) {
            if (grid[row][col] > 0) {
                const total = bestFrom(row, col, grid[row][col], new Set([row * cols + col]));
                const before = answer;
                answer = Math.max(before, total);
            }
        }
    }
    return answer;
}
