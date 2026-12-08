/**
 * @param {number[]} nums
 * @return {number}
 */
function countSpecialSubsequences(nums) {
    const MOD = 1000000007;
    // zeros: ways to pick only 0s so far; ones: 0s then 1s; twos: 0s, then 1s, then 2s.
    let zeros = 0, ones = 0, twos = 0;
    for (const x of nums) {
        if (x === 0) {
            zeros = (2 * zeros + 1) % MOD;
        } else if (x === 1) {
            ones = (2 * ones + zeros) % MOD;
        } else {
            twos = (2 * twos + ones) % MOD;
        }
    }
    return twos;
}
