/**
 * @param {number[][]} grid
 * @return {number}
 */
function orangesRotting(grid) {
    const rows = grid.length, cols = grid[0].length;
    const tray = grid.map(row => row.slice());
    const dr = [-1, 1, 0, 0], dc = [0, 0, -1, 1];
    let minutes = 0;
    while (true) {
        // Collect first, so the oranges that rot this minute can't pass the rot on within it.
        const rotting = [];
        for (let r = 0; r < rows; r++) {
            for (let c = 0; c < cols; c++) {
                if (tray[r][c] !== 1) continue;
                for (let d = 0; d < 4; d++) {
                    const nr = r + dr[d], nc = c + dc[d];
                    if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && tray[nr][nc] === 2) {
                        rotting.push([r, c]);
                        break;
                    }
                }
            }
        }
        if (rotting.length === 0) break;
        for (const [r, c] of rotting) tray[r][c] = 2;
        minutes++;
    }
    return tray.some(row => row.includes(1)) ? -1 : minutes;
}
