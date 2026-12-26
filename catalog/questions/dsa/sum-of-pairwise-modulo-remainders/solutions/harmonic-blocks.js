function pairwiseModSum(n) {
    const MOD = 1000000007;
    let total = 0;
    for (let i = 1; i <= n; i++) {
        const q = Math.floor(n / i), r = n % i;
        const smaller = i * (n - i);  // i mod j is i for every j above i
        const blocks = (q - 1) * i * (i - 1) / 2;  // full blocks of j mod i: 0 to i - 1 each
        const leftover = r * (r + 1) / 2;  // the leftover of j mod i: 0 to r
        total = (total + smaller + blocks + leftover) % MOD;
    }
    return (2 * total) % MOD;
}
