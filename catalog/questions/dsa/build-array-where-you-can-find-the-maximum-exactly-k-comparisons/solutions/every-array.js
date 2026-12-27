/**
 * @param {number} n
 * @param {number} m
 * @param {number} k
 * @return {number}
 */
function numOfArrays(n, m, k) {
    const MOD = 1000000007;

    function extend(placed, best, raises) {
        if (placed === n) return raises === k ? 1 : 0;
        let count = 0;
        for (let value = 1; value <= m; value++) {
            if (value > best) {
                count += extend(placed + 1, value, raises + 1); // a new best
            } else {
                count += extend(placed + 1, best, raises); // a tie or smaller: nothing changes
            }
        }
        return count % MOD;
    }

    return extend(0, 0, 0);
}
