function countPartitions(n, k) {
    const MOD = 1000000007;
    let prev = new Array(k + 1).fill(0);
    prev[0] = 1;
    for (let i = 1; i <= n; i++) {
        const cur = new Array(k + 1).fill(0);
        for (let j = 1; j <= Math.min(i, k); j++) {
            cur[j] = (j * prev[j] + prev[j - 1]) % MOD;
        }
        prev = cur;
    }
    return prev[k];
}
