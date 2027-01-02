function smallestClosedWalk(grid, startRow, startCol, k) {
    const n = grid.length, m = grid[0].length;
    const dr = [1, 0, 0, -1];
    const dc = [0, -1, 1, 0];
    const letters = ['D', 'L', 'R', 'U'];
    // can[left][r][c]: from (r, c), some walk of exactly `left` steps ends on the start.
    const can = [];
    for (let t = 0; t <= k; t++) {
        can.push(Array.from({length: n}, () => new Array(m).fill(false)));
    }
    can[0][startRow][startCol] = true;
    for (let left = 1; left <= k; left++) {
        for (let r = 0; r < n; r++) {
            for (let c = 0; c < m; c++) {
                if (grid[r][c] === 1) continue;
                for (let d = 0; d < 4; d++) {
                    const nr = r + dr[d], nc = c + dc[d];
                    if (nr >= 0 && nr < n && nc >= 0 && nc < m && can[left - 1][nr][nc]) {
                        can[left][r][c] = true;
                        break;
                    }
                }
            }
        }
    }
    if (!can[k][startRow][startCol]) return '';
    const out = [];
    let r = startRow, c = startCol;
    for (let left = k - 1; left >= 0; left--) {  // the steps left once this move is made
        for (let d = 0; d < 4; d++) {
            const nr = r + dr[d], nc = c + dc[d];
            if (nr >= 0 && nr < n && nc >= 0 && nc < m && can[left][nr][nc]) {
                out.push(letters[d]);
                r = nr;
                c = nc;
                break;
            }
        }
    }
    return out.join('');
}
