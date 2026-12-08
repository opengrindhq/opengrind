function countProductSubsequences(nums, p) {
    const MOD = 1000000007;
    const ways = new Array(p + 1).fill(0);
    ways[1] = 1;
    for (const x of nums) {
        if (x > p) continue;
        for (let v = p; v >= x; v--) {
            if (v % x === 0) {
                ways[v] = (ways[v] + ways[v / x]) % MOD;
            }
        }
    }
    let total = 0;
    for (const w of ways) total = (total + w) % MOD;
    return (total - 1 + MOD) % MOD;
}
