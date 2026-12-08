function findPaths(m, n, maxMove, startRow, startColumn) {
    const MOD = 1000000007;
    const DR = [1, -1, 0, 0];
    const DC = [0, 0, 1, -1];
    let ways = Array.from({length: m}, () => new Array(n).fill(0));
    ways[startRow][startColumn] = 1;
    let out = 0;
    for (let step = 0; step < maxMove; step++) {
        const nxt = Array.from({length: m}, () => new Array(n).fill(0));
        for (let r = 0; r < m; r++) {
            for (let c = 0; c < n; c++) {
                const w = ways[r][c];
                if (w === 0) continue;
                for (let k = 0; k < 4; k++) {
                    const nr = r + DR[k], nc = c + DC[k];
                    if (nr >= 0 && nr < m && nc >= 0 && nc < n) nxt[nr][nc] = (nxt[nr][nc] + w) % MOD;
                    else out = (out + w) % MOD;
                }
            }
        }
        ways = nxt;
    }
    return out;
}
