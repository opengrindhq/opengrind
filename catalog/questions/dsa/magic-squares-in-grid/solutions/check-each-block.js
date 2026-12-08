function numMagicSquaresInside(grid) {
    const rows = grid.length, cols = grid[0].length;
    let count = 0;
    for (let r = 0; r + 3 <= rows; r++) {
        for (let c = 0; c + 3 <= cols; c++) {
            const cells = [];
            for (let i = 0; i < 3; i++)
                for (let j = 0; j < 3; j++)
                    cells.push(grid[r + i][c + j]);
            cells.sort((x, y) => x - y);
            if (cells.some((v, t) => v !== t + 1)) continue;
            let magic = true;
            for (let i = 0; i < 3; i++) {
                const rowSum = grid[r + i][c] + grid[r + i][c + 1] + grid[r + i][c + 2];
                const colSum = grid[r][c + i] + grid[r + 1][c + i] + grid[r + 2][c + i];
                if (rowSum !== 15 || colSum !== 15) magic = false;
            }
            const d1 = grid[r][c] + grid[r + 1][c + 1] + grid[r + 2][c + 2];
            const d2 = grid[r][c + 2] + grid[r + 1][c + 1] + grid[r + 2][c];
            if (d1 !== 15 || d2 !== 15) magic = false;
            if (magic) count++;
        }
    }
    return count;
}
