function pairwiseModSum(n) {
    const MOD = 1000000007;
    let total = 0;
    for (let i = 1; i <= n; i++) {
        for (let j = 1; j <= n; j++) {
            total += i % j + j % i;
        }
    }
    return total % MOD;
}
