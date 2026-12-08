/**
 * @param {number} n
 * @param {number} k
 * @return {number}
 */
function countSegmentSets(n, k) {
    const MOD = 1000000007;
    const top = n + k - 1;
    // row[j] = C(i, j) for the current i, built with Pascal's rule.
    const row = new Array(top + 1).fill(0);
    row[0] = 1;
    for (let i = 1; i <= top; i++) {
        for (let j = i; j >= 1; j--) row[j] = (row[j] + row[j - 1]) % MOD;
    }
    return row[2 * k];
}
