function countPartitions(n, k) {
    const MOD = 1000000007;
    const table = Array.from({length: n + 1}, () => new Array(k + 1).fill(0));
    table[0][0] = 1;
    for (let i = 1; i <= n; i++) {
        for (let j = 1; j <= Math.min(i, k); j++) {
            table[i][j] = (table[i - 1][j - 1] + table[i - j][j]) % MOD;
        }
    }
    return table[n][k];
}
