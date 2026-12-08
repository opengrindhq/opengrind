/**
 * @param {number[][]} grid
 * @return {number}
 */
function islandPerimeter(grid) {
    const rows = grid.length, cols = grid[0].length;
    const dr = [-1, 1, 0, 0];
    const dc = [0, 0, -1, 1];
    let total = 0;
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            if (grid[r][c] !== 1) continue;
            for (let d = 0; d < 4; d++) {
                const nr = r + dr[d], nc = c + dc[d];
                // Off the grid counts as water.
                const inside = nr >= 0 && nr < rows && nc >= 0 && nc < cols;
                if (!inside || grid[nr][nc] === 0) total++;
            }
        }
    }
    return total;
}
