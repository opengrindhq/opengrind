function checkRecord(n) {
    const MOD = 1000000007;
    let ways = [[1, 0, 0], [0, 0, 0]];
    for (let day = 0; day < n; day++) {
        const nxt = [[0, 0, 0], [0, 0, 0]];
        for (let a = 0; a < 2; a++) {
            for (let l = 0; l < 3; l++) {
                const v = ways[a][l];
                nxt[a][0] = (nxt[a][0] + v) % MOD;
                if (a === 0) nxt[1][0] = (nxt[1][0] + v) % MOD;
                if (l < 2) nxt[a][l + 1] = (nxt[a][l + 1] + v) % MOD;
            }
        }
        ways = nxt;
    }
    let total = 0;
    for (const row of ways)
        for (const x of row) total = (total + x) % MOD;
    return total;
}
