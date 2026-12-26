function countProductSubsequences(nums, p) {
    const MOD = 1000000007;
    // ways[v] counts the subsequences so far with product v. The empty choice has product 1.
    const ways = new Array(p + 1).fill(0);
    ways[1] = 1;
    for (const x of nums) {
        if (x > p) continue;
        // Downward, so box v / x has not changed yet and x is used at most once.
        for (let v = p; v >= x; v--) {
            const remainder = v % x;
            if (remainder === 0) {
                const before = v / x;
                const without = ways[v];
                const joined = ways[before];
                ways[v] = (without + joined) % MOD;
            }
        }
    }
    let total = 0;
    for (const w of ways) total = (total + w) % MOD;
    return (total - 1 + MOD) % MOD;
}
