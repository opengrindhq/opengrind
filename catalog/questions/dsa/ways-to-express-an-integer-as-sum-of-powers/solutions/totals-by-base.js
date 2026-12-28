/**
 * @param {number} n
 * @param {number} x
 * @return {number}
 */
function numberOfWays(n, x) {
    const MOD = 1000000007;
    const ways = new Array(n + 1).fill(0);
    ways[0] = 1; // the empty set makes 0
    for (let base = 1; ; base++) {
        let power = 1;
        for (let k = 0; k < x; k++) power *= base;
        if (power > n) break;
        // Going down from the top total means each base is added at most once to any total.
        for (let total = n; total >= power; total--) {
            const rest = total - power;
            const skip = ways[total]; // the sets without this base
            const take = ways[rest]; // the sets with it
            ways[total] = (skip + take) % MOD;
        }
    }
    return ways[n];
}
