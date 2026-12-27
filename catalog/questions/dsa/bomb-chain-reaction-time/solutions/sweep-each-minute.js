/**
 * @param {number[][]} grid
 * @return {number}
 */
function detonationTime(grid) {
    const rows = grid.length, cols = grid[0].length;
    const state = grid.map(row => row.slice());
    const dr = [-1, 1, 0, 0], dc = [0, 0, -1, 1];
    let minute = 0;
    while (true) {
        // Collect first, so a bomb set off in this minute waits for the next one.
        const exploding = [];
        for (let r = 0; r < rows; r++) {
            for (let c = 0; c < cols; c++) {
                if (state[r][c] === 2) exploding.push([r, c]);
            }
        }
        if (exploding.length === 0) break;
        minute++;
        for (const [r, c] of exploding) {
            state[r][c] = 3;
            for (let k = 0; k < 4; k++) {
                const nr = r + dr[k], nc = c + dc[k];
                if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && state[nr][nc] === 1) {
                    state[nr][nc] = 2;
                }
            }
        }
    }
    for (const row of state) {
        if (row.includes(1)) return -1;
    }
    return minute;
}
