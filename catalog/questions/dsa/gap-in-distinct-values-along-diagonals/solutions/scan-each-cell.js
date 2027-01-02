function diagonalGap(grid) {
    const m = grid.length, n = grid[0].length;
    const answer = Array.from({length: m}, () => new Array(n).fill(0));
    for (let r = 0; r < m; r++) {
        for (let c = 0; c < n; c++) {
            const up = new Set(), down = new Set();
            for (let a = r - 1, b = c - 1; a >= 0 && b >= 0; a--, b--) up.add(grid[a][b]);
            for (let a = r + 1, b = c + 1; a < m && b < n; a++, b++) down.add(grid[a][b]);
            answer[r][c] = Math.abs(up.size - down.size);
        }
    }
    return answer;
}
