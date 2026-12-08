function splitBest(br, tl) {
    const n = br.length;
    const top = new Array(n + 1).fill(0);
    const bottom = new Array(n + 1).fill(0);
    for (let r = 1; r <= n; r++) top[r] = Math.max(top[r - 1], Math.max(...br[r - 1]));
    for (let r = n - 1; r >= 0; r--) bottom[r] = Math.max(bottom[r + 1], Math.max(...tl[r]));
    let best = 0;
    for (let r = 1; r < n; r++) best = Math.max(best, Math.min(top[r], bottom[r]));
    return best;
}

function transposeInts(g) {
    return g[0].map((_, j) => g.map(row => row[j]));
}

function largestSquarePair(grid) {
    const n = grid.length, m = grid[0].length;
    const br = Array.from({length: n}, () => new Array(m).fill(0));
    const tl = Array.from({length: n}, () => new Array(m).fill(0));
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < m; j++) {
            if (grid[i][j]) {
                const up = i > 0 ? br[i - 1][j] : 0;
                const left = j > 0 ? br[i][j - 1] : 0;
                const diag = i > 0 && j > 0 ? br[i - 1][j - 1] : 0;
                br[i][j] = Math.min(up, left, diag) + 1;
            }
        }
    }
    for (let i = n - 1; i >= 0; i--) {
        for (let j = m - 1; j >= 0; j--) {
            if (grid[i][j]) {
                const down = i + 1 < n ? tl[i + 1][j] : 0;
                const right = j + 1 < m ? tl[i][j + 1] : 0;
                const diag = i + 1 < n && j + 1 < m ? tl[i + 1][j + 1] : 0;
                tl[i][j] = Math.min(down, right, diag) + 1;
            }
        }
    }
    return Math.max(splitBest(br, tl), splitBest(transposeInts(br), transposeInts(tl)));
}
