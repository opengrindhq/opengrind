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
        // How many good subsequences end one below x and one above it, and their totals.
        const low = cnt[i - 1];
        const high = cnt[i + 1];
        const lowTotal = tot[i - 1];
        const highTotal = tot[i + 1];
        // Each one that x joins keeps its old sum and gains x.
        const fromLow = lowTotal + x * low;
        const fromHigh = highTotal + x * high;
        // The new element alone counts too.
        const ways = 1 + low + high;
        const sums = (x + fromLow + fromHigh) % MOD;
        cnt[i] = (cnt[i] + ways) % MOD;
        tot[i] = (tot[i] + sums) % MOD;
        answer = (answer + sums) % MOD;
    }
    return answer;
}
