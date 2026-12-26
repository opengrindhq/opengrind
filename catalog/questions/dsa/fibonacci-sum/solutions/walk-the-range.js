function fibRangeSum(n, m) {
    const MOD = 1000000007;
    let a = 0;
    let b = 1;
    let total = 0;
    for (let i = 0; i <= m; i++) {
        if (i >= n) {
            total = (total + a) % MOD;
        }
        [a, b] = [b, (a + b) % MOD];
    }
    return total;
}
