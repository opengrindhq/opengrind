function smallestClosedWalk(grid, startRow, startCol, k) {
    const n = grid.length, m = grid[0].length;
    const dr = [1, 0, 0, -1];
    const dc = [0, -1, 1, 0];
    const letters = ['D', 'L', 'R', 'U'];
    // can[t][r][c]: at (r, c) after t steps, the walk can still return to the start in the k - t steps left.
    const can = [];
    for (let t = 0; t <= k; t++) {
        can.push(Array.from({length: n}, () => new Array(m).fill(false)));
    }
    can[k][startRow][startCol] = true;
    for (let t = k - 1; t >= 0; t--) {
        for (let r = 0; r < n; r++) {
            for (let c = 0; c < m; c++) {
                if (grid[r][c] === 1) continue;
                for (let d = 0; d < 4; d++) {
                    const nr = r + dr[d], nc = c + dc[d];
                    if (nr >= 0 && nr < n && nc >= 0 && nc < m && can[t + 1][nr][nc]) {
                        can[t][r][c] = true;
                        break;
                    }
                }
            }
        }
    }
    if (!can[0][startRow][startCol]) return '';
    const out = [];
    let r = startRow, c = startCol;
    for (let t = 0; t < k; t++) {
        for (let d = 0; d < 4; d++) {
            const nr = r + dr[d], nc = c + dc[d];
            if (nr >= 0 && nr < n && nc >= 0 && nc < m && can[t + 1][nr][nc]) {
                out.push(letters[d]);
                r = nr;
                c = nc;
                break;
            }
        }
    }
    return out.join('');
}
