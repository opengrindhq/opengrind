function lenOfVDiagonal(grid) {
    // Directions in clockwise order on the screen: down-right, down-left, up-left, up-right.
    const DI = [1, 1, -1, -1];
    const DJ = [1, -1, -1, 1];
    const n = grid.length, m = grid[0].length;
    const nxt = (v) => (v === 2 ? 0 : 2);
    // arrive[k][i * m + j]: longest valid run ending at (i, j) after moving in direction k from a 1.
    // leave[k][i * m + j]: longest valid run starting at (i, j) and moving in direction k.
    const arrive = [], leave = [];
    for (let k = 0; k < 4; k++) {
        arrive.push(new Int32Array(n * m));
        leave.push(new Int32Array(n * m));
    }
    for (let k = 0; k < 4; k++) {
        for (let step = 0; step < n; step++) {
            const i = DI[k] === 1 ? step : n - 1 - step;
            for (let j = 0; j < m; j++) {
                const v = grid[i][j];
                if (v === 1) {
                    arrive[k][i * m + j] = 1;
                    continue;
                }
                const pi = i - DI[k], pj = j - DJ[k];
                if (pi >= 0 && pi < n && pj >= 0 && pj < m && arrive[k][pi * m + pj] > 0 && v === nxt(grid[pi][pj])) {
                    arrive[k][i * m + j] = arrive[k][pi * m + pj] + 1;
                }
            }
        }
    }
    for (let k = 0; k < 4; k++) {
        for (let step = 0; step < n; step++) {
            const i = DI[k] === 1 ? n - 1 - step : step;
            for (let j = 0; j < m; j++) {
                const si = i + DI[k], sj = j + DJ[k];
                if (si >= 0 && si < n && sj >= 0 && sj < m && grid[si][sj] === nxt(grid[i][j])) {
                    leave[k][i * m + j] = 1 + leave[k][si * m + sj];
                } else {
                    leave[k][i * m + j] = 1;
                }
            }
        }
    }
    let ans = 0;
    for (let k = 0; k < 4; k++) {
        const k2 = (k + 1) % 4;
        for (let i = 0; i < n; i++) {
            for (let j = 0; j < m; j++) {
                const a = arrive[k][i * m + j];
                if (a === 0) continue;
                ans = Math.max(ans, a);
                const ti = i + DI[k2], tj = j + DJ[k2];
                if (ti >= 0 && ti < n && tj >= 0 && tj < m && grid[ti][tj] === nxt(grid[i][j])) {
                    ans = Math.max(ans, a + leave[k2][ti * m + tj]);
                }
            }
        }
    }
    return ans;
}
