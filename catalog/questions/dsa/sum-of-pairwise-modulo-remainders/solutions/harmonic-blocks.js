function pairwiseModSum(n) {
    const MOD = 1000000007;
    let total = 0;
    for (let i = 1; i <= n; i++) {
        const q = Math.floor(n / i), r = n % i;
        total = (total + i * (n - i) + (q - 1) * i * (i - 1) / 2 + r * (r + 1) / 2) % MOD;
    }
    return (2 * total) % MOD;
}
