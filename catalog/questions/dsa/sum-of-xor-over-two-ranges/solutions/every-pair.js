/**
 * @param {number} a
 * @param {number} b
 * @param {number} c
 * @param {number} d
 * @return {number}
 */
function xorSum(a, b, c, d) {
    const MOD = 1000000007;
    let total = 0;
    for (let i = a; i <= b; i++) {
        for (let j = c; j <= d; j++) {
            const value = i ^ j;
            total += value;
        }
    }
    return total % MOD;
}
