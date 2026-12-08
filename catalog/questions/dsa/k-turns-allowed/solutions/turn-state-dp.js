function countTurnPaths(n, m, k) {
    const MOD = 1000000007;
    if (n === 1 && m === 1) return 1;
    const T = Math.min(k, n + m);
    const table = () => Array.from({ length: n }, () =>
        Array.from({ length: m }, () => new Array(T + 1).fill(0)));
    const right = table();
    const down = table();
    if (m >= 2) right[0][1][0] = 1;
    if (n >= 2) down[1][0][0] = 1;
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < m; j++) {
            if (i === 0 && j === 0) continue;
            for (let t = 0; t <= T; t++) {
                if (j >= 1) {
                    right[i][j][t] += right[i][j - 1][t];
                    if (t >= 1) right[i][j][t] += down[i][j - 1][t - 1];
                }
                if (i >= 1) {
                    down[i][j][t] += down[i - 1][j][t];
                    if (t >= 1) down[i][j][t] += right[i - 1][j][t - 1];
                }
                right[i][j][t] %= MOD;
                down[i][j][t] %= MOD;
            }
        }
    }
    let total = 0;
    for (let t = 0; t <= T; t++) {
        total += right[n - 1][m - 1][t] + down[n - 1][m - 1][t];
    }
    return total % MOD;
}
