function numMagicSquaresInside(grid) {
    const rows = grid.length, cols = grid[0].length;
    let count = 0;
    for (let r = 0; r + 3 <= rows; r++) {
        for (let c = 0; c + 3 <= cols; c++) {
            const cells = [], lines = [];
            for (let i = 0; i < 3; i++)
                for (let j = 0; j < 3; j++)
                    cells.push(grid[r + i][c + j]);
            cells.sort((x, y) => x - y);
            if (cells.some((value, k) => value !== k + 1)) continue;
            // With 1 to 9 each used once, every line of a magic square adds to 15.
            for (let i = 0; i < 3; i++)
                lines.push(grid[r + i][c] + grid[r + i][c + 1] + grid[r + i][c + 2]);
            for (let j = 0; j < 3; j++)
                lines.push(grid[r][c + j] + grid[r + 1][c + j] + grid[r + 2][c + j]);
            lines.push(grid[r][c] + grid[r + 1][c + 1] + grid[r + 2][c + 2]);
            lines.push(grid[r][c + 2] + grid[r + 1][c + 1] + grid[r + 2][c]);
            if (lines.every((total) => total === 15)) count++;
        }
    }
    return count;
}
