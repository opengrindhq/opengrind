/**
 * @param {number[]} deliciousness
 * @return {number}
 */
function countPairs(deliciousness) {
    const MOD = 1000000007;
    const seen = new Map(); // score -> how many earlier dishes have it
    let total = 0;
    for (const value of deliciousness) {
        let found = 0;
        // Sums are at most 2^21, so the powers 2^0 up to 2^21 cover every case.
        for (let k = 0; k <= 21; k++) {
            const partner = (1 << k) - value;
            const matches = seen.get(partner) || 0;
            found += matches;
        }
        total += found;
        seen.set(value, (seen.get(value) || 0) + 1);
    }
    return total % MOD;
}
