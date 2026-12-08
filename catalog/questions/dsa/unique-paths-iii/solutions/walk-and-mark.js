function countWalks(grid) {
    const rows = grid.length, cols = grid[0].length;
    let walkable = 0, startRow = 0, startCol = 0, finishRow = 0, finishCol = 0;
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            if (grid[r][c] !== -1) walkable++;
            if (grid[r][c] === 1) {
                startRow = r;
                startCol = c;
            } else if (grid[r][c] === 2) {
                finishRow = r;
                finishCol = c;
            }
        }
    }
    const used = Array.from({ length: rows }, () => new Array(cols).fill(false));
    const moves = [[-1, 0], [1, 0], [0, -1], [0, 1]];

    // visited counts the cells this walk has entered so far, the current one included.
    const walk = (r, c, visited) => {
        if (r === finishRow && c === finishCol) return visited === walkable ? 1 : 0;
        let total = 0;
        used[r][c] = true;
        for (const [dr, dc] of moves) {
            const nr = r + dr, nc = c + dc;
            if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && grid[nr][nc] !== -1 && !used[nr][nc]) {
                total += walk(nr, nc, visited + 1);
            }
        }
        used[r][c] = false;
        return total;
    };
    return walk(startRow, startCol, 1);
}
