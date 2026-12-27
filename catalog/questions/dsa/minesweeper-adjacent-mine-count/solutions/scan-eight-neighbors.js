function adjacentMineCounts(grid) {
    const rows = grid.length, cols = grid[0].length;
    const out = Array.from({ length: rows }, () => new Array(cols).fill(''));
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            if (grid[r][c] === 'x') {
                out[r][c] = 'x';
                continue;
            }
            let count = 0;
            for (let dr = -1; dr <= 1; dr++) {
                for (let dc = -1; dc <= 1; dc++) {
                    const nr = r + dr, nc = c + dc;
                    if ((dr !== 0 || dc !== 0) && nr >= 0 && nr < rows && nc >= 0 && nc < cols && grid[nr][nc] === 'x') {
                        count++;
                    }
                }
            }
            out[r][c] = String(count);
        }
    }
    return out;
}
