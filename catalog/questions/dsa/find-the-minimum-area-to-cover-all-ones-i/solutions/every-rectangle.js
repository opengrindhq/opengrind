/**
 * @param {number[][]} grid
 * @return {number}
 */
function minimumArea(grid) {
    const m = grid.length, n = grid[0].length;
    let total = 0;
    for (const row of grid) {
        for (const cell of row) {
            if (cell === 1) total++;
        }
    }
    let best = m * n; // the whole grid always holds every 1
    for (let top = 0; top < m; top++) {
        for (let bottom = top; bottom < m; bottom++) {
            for (let left = 0; left < n; left++) {
                for (let right = left; right < n; right++) {
                    const height = bottom - top + 1;
                    const width = right - left + 1;
                    const area = height * width;
                    let inside = 0;
                    for (let i = top; i <= bottom; i++) {
                        for (let j = left; j <= right; j++) {
                            if (grid[i][j] === 1) inside++;
                        }
                    }
                    if (inside === total) best = Math.min(best, area);
                }
            }
        }
    }
    return best;
}
