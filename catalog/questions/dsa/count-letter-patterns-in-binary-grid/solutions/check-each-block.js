function countIsolatedLetters(grid) {
    const m = grid.length, n = grid[0].length;
    const letters = {'101111101': 0, '111010111': 1, '111010010': 2};
    const border = [[-1,0],[-1,1],[-1,2],[3,0],[3,1],[3,2],[0,-1],[1,-1],[2,-1],[0,3],[1,3],[2,3]];
    const counts = [0, 0, 0];
    for (let r = 0; r + 3 <= m; r++) {
        for (let c = 0; c + 3 <= n; c++) {
            let key = '';
            for (let dr = 0; dr < 3; dr++)
                for (let dc = 0; dc < 3; dc++)
                    key += grid[r + dr][c + dc];
            if (!(key in letters)) continue;
            let alone = true;
            for (const [dr, dc] of border) {
                const x = r + dr, y = c + dc;
                if (x >= 0 && x < m && y >= 0 && y < n && grid[x][y] === 1) alone = false;
            }
            if (alone) counts[letters[key]]++;
        }
    }
    return counts;
}
