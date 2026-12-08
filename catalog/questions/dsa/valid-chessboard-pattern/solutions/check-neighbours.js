function isValidChessboard(grid) {
    const rows = grid.length, cols = grid[0].length;
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            if (c + 1 < cols && grid[r][c] === grid[r][c + 1]) return false;
            if (r + 1 < rows && grid[r][c] === grid[r + 1][c]) return false;
        }
    }
    return true;
}
