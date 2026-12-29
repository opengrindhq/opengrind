// Directions in clockwise order on the screen: down-right, down-left, up-left, up-right.
const DI = [1, 1, -1, -1];
const DJ = [1, -1, -1, 1];
// AFTER[v] is the value that must come right after v on a run.
const AFTER = [2, 2, 0];

function lenOfVDiagonal(grid) {
    const n = grid.length, m = grid[0].length;
    const table = () => Array.from({length: n}, () => new Array(m).fill(0));
    // arrive[k][i][j]: longest valid run that ends at (i, j), having moved in direction k from a 1. 0 if none does.
    // leave[k][i][j]: longest stretch that starts at (i, j), moves in direction k and keeps the pattern.
    const arrive = [table(), table(), table(), table()];
    const leave = [table(), table(), table(), table()];
    for (let k = 0; k < 4; k++) {
        const di = DI[k], dj = DJ[k];
        const came = arrive[k];
        // The cell behind (i, j) must be counted first.
        for (let i = di === 1 ? 0 : n - 1; i >= 0 && i < n; i += di) {
            const pi = i - di;
            for (let j = 0; j < m; j++) {
                const pj = j - dj;
                if (grid[i][j] === 1) {
                    came[i][j] = 1;
                } else if (pi >= 0 && pi < n && pj >= 0 && pj < m && came[pi][pj] > 0
                    && grid[i][j] === AFTER[grid[pi][pj]]) {
                    came[i][j] = came[pi][pj] + 1;
                }
            }
        }
    }
    for (let way = 0; way < 4; way++) {
        const di = DI[way], dj = DJ[way];
        const goes = leave[way];
        // The cell ahead of (i, j) must be counted first.
        for (let i = di === 1 ? n - 1 : 0; i >= 0 && i < n; i -= di) {
            const si = i + di;
            for (let j = 0; j < m; j++) {
                const sj = j + dj;
                goes[i][j] = 1;
                if (si >= 0 && si < n && sj >= 0 && sj < m && grid[si][sj] === AFTER[grid[i][j]]) {
                    goes[i][j] = 1 + goes[si][sj];
                }
            }
        }
    }
    let best = 0;
    for (let k1 = 0; k1 < 4; k1++) {
        const k2 = (k1 + 1) % 4;
        const di = DI[k2], dj = DJ[k2];
        // joined[i][j]: the longest run that arrives at (i, j) in direction k1 and turns there.
        const joined = table();
        for (let i = 0; i < n; i++) {
            const ti = i + di;
            for (let j = 0; j < m; j++) {
                if (arrive[k1][i][j] > 0) {
                    const tj = j + dj;
                    joined[i][j] = arrive[k1][i][j];
                    if (ti >= 0 && ti < n && tj >= 0 && tj < m && grid[ti][tj] === AFTER[grid[i][j]]) {
                        joined[i][j] += leave[k2][ti][tj];
                    }
                    best = Math.max(best, joined[i][j]);
                }
            }
        }
    }
    return best;
}
