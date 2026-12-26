/**
 * @param {number[]} nums
 * @param {number[][]} queries
 * @return {number[]}
 */
function repeatedRangeSums(nums, queries) {
    const MOD = 1000000007n;
    const n = nums.length;
    const answers = [];
    for (const [l, r] of queries) {
        let total = 0n;
        for (let pos = l; pos <= r; pos++) {
            total += BigInt(nums[(pos - 1) % n]);
        }
        answers.push(Number(total % MOD));
    }
    return answers;
}
