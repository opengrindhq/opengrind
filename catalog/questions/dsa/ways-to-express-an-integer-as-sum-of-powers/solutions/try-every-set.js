/**
 * @param {number} n
 * @param {number} x
 * @return {number}
 */
function numberOfWays(n, x) {
    const MOD = 1000000007;
    function count(remaining, base) {
        const power = base ** x;
        if (remaining === 0) return 1;
        if (power > remaining) return 0;
        let ways = 0;
        // Take this number's power, or take 0: leave the number out. Nothing is remembered between branches.
        for (const taken of [power, 0]) ways += count(remaining - taken, base + 1);
        return ways;
    }
    const total = count(n, 1);
    return total % MOD;
}
