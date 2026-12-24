function findPaths(m, n, maxMove, startRow, startColumn) {
    const MOD = 1000000007;
    const DR = [1, -1, 0, 0];
    const DC = [0, 0, 1, -1];
    // paths still on the grid, counted by cell
    let ways = Array.from({length: m}, () => new Array(n).fill(0));
    ways[startRow][startColumn] = 1;
    let out = 0; // paths that have left the grid
    for (let move = 1; move <= maxMove; move++) {
        const nxt = Array.from({length: m}, () => new Array(n).fill(0));
        for (let r = 0; r < m; r++) {
            for (let c = 0; c < n; c++) {
                const w = ways[r][c];
                if (w === 0) continue;
                let exits = 0;
                for (let k = 0; k < 4; k++) {
                    const nr = r + DR[k], nc = c + DC[k];
                    if (nr >= 0 && nr < m && nc >= 0 && nc < n) nxt[nr][nc] = (nxt[nr][nc] + w) % MOD;
                    else exits++;
                }
                // These paths end here, so they are counted once and dropped.
                const leaving = w * exits;
                const total = out + leaving;
                out = total % MOD;
            }
        }
        ways = nxt;
    }
    return out;
}
