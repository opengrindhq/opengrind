function countAdjacentOnes(grid) {
    const n = grid.length, m = grid[0].length;
    const dr = [-1, 1, 0, 0];
    const dc = [0, 0, -1, 1];
    let total = 0;
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < m; j++) {
            if (grid[i][j] !== 0) continue;
            for (let k = 0; k < 4; k++) {
                const r = i + dr[k], c = j + dc[k];
                const inside = r >= 0 && r < n && c >= 0 && c < m;
                if (inside && grid[r][c] === 1) total++;
            }
        }
    }
    return total;
}
