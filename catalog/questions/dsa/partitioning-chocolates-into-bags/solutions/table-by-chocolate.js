function countPartitions(n, k) {
    const MOD = 1000000007;
    const start = new Array(k + 1).fill(0);
    start[0] = 1; // no chocolates: one way with no bags
    let prev = start;
    for (let i = 1; i <= n; i++) {
        const cur = new Array(k + 1).fill(0);
        for (let j = 1; j <= Math.min(i, k); j++) {
            const joined = j * prev[j]; // chocolate i joins one of the j bags
            const alone = prev[j - 1]; // chocolate i gets its own bag
            const ways = (joined + alone) % MOD;
            cur[j] = ways;
        }
        prev = cur;
    }
    return prev[k];
}
