/**
 * @param {number[]} deliciousness
 * @return {number}
 */
function countPairs(deliciousness) {
    const MOD = 1000000007;
    const seen = new Map();
    let total = 0;
    for (const value of deliciousness) {
        // Sums are at most 2^21, so the powers 2^0 up to 2^21 cover every case.
        for (let k = 0; k <= 21; k++) {
            total += seen.get(2 ** k - value) || 0;
        }
        seen.set(value, (seen.get(value) || 0) + 1);
    }
    return total % MOD;
}
