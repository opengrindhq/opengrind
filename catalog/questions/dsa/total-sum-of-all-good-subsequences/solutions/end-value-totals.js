/**
 * @param {number[]} nums
 * @return {number}
 */
function sumOfGoodSubsequences(nums) {
    const MOD = 1000000007;
    let maxValue = 0;
    for (const x of nums) {
        maxValue = Math.max(maxValue, x);
    }
    // Index v + 1 holds value v, so the neighbours v - 1 and v + 1 always have a cell.
    const cnt = new Array(maxValue + 4).fill(0);  // good subsequences that end with each value
    const tot = new Array(maxValue + 4).fill(0);  // their total sum
    let answer = 0;
    for (const x of nums) {
        const i = x + 1;
        // The new element alone, plus every good subsequence it can extend.
        const ways = 1 + cnt[i - 1] + cnt[i + 1];
        // Each extended subsequence gains x in its sum.
        const sums = (x + tot[i - 1] + x * cnt[i - 1] + tot[i + 1] + x * cnt[i + 1]) % MOD;
        cnt[i] = (cnt[i] + ways) % MOD;
        tot[i] = (tot[i] + sums) % MOD;
        answer = (answer + sums) % MOD;
    }
    return answer;
}
