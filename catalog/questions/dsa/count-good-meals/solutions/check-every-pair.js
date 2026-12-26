/**
 * @param {number[]} deliciousness
 * @return {number}
 */
function countPairs(deliciousness) {
    const MOD = 1000000007;
    let total = 0;
    const n = deliciousness.length;
    for (let i = 0; i < n - 1; i++) {
        for (let j = i + 1; j < n; j++) {
            const s = deliciousness[i] + deliciousness[j];
            // A power of two has exactly one bit set; zero has none.
            if (s > 0 && (s & (s - 1)) === 0) {
                total++;
            }
        }
    }
    return total % MOD;
}
