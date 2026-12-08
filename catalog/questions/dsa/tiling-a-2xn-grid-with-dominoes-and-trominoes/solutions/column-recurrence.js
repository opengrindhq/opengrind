function countTilings(n) {
    const MOD = 1000000007;
    const f = [1, 1, 2];
    if (n <= 2) return f[n];
    for (let i = 3; i <= n; i++) {
        f.push((f[i - 1] + f[i - 2] + 2 * f[i - 3]) % MOD);
    }
    return f[n];
}
