/**
 * @param {number} n
 * @return {number}
 */
function countStrings(n) {
    const MOD = 1000000007;
    let dp = [[0, 0, 0], [0, 0, 0]];
    dp[0][0] = 1;
    for (let step = 0; step < n; step++) {
        const nxt = [[0, 0, 0], [0, 0, 0]];
        for (let b = 0; b < 2; b++) {
            for (let c = 0; c < 3; c++) {
                const v = dp[b][c];
                if (v === 0) continue;
                nxt[b][c] = (nxt[b][c] + v) % MOD;
                if (b < 1) nxt[b + 1][c] = (nxt[b + 1][c] + v) % MOD;
                if (c < 2) nxt[b][c + 1] = (nxt[b][c + 1] + v) % MOD;
            }
        }
        dp = nxt;
    }
    let total = 0;
    for (let b = 0; b < 2; b++)
        for (let c = 0; c < 3; c++) total = (total + dp[b][c]) % MOD;
    return total;
}
