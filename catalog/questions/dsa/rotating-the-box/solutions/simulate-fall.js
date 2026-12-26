/**
 * @param {string[][]} boxGrid
 * @return {string[][]}
 */
function rotateTheBox(boxGrid) {
    const m = boxGrid.length, n = boxGrid[0].length;
    // Clockwise turn: the cell at row r, column c moves to row c, column m - 1 - r.
    const grid = Array.from({ length: n }, (_, i) => Array.from({ length: m }, (_, j) => boxGrid[m - 1 - j][i]));
    let moved = true;
    while (moved) {
        moved = false;
        // Sweep from the bottom up, so a stone that just fell is not moved again in the same sweep.
        for (let i = n - 2; i >= 0; i--) {
            for (let j = 0; j < m; j++) {
                if (grid[i][j] === "#" && grid[i + 1][j] === ".") {
                    grid[i][j] = ".";
                    grid[i + 1][j] = "#";
                    moved = true;
                }
            }
        }
    }
    return grid;
}
