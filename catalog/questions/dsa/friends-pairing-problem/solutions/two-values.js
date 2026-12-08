function countPairings(n) {
    const MOD = 1000000007;
    let prev = 1, cur = 1;
    for (let k = 2; k <= n; k++) {
        const next = (cur + (k - 1) * prev) % MOD;
        prev = cur;
        cur = next;
    }
    return cur;
}
