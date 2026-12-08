/**
 * @param {number[]} nums
 * @param {number[][]} requests
 * @return {number}
 */
function maxSumRangeQuery(nums, requests) {
    const MOD = 1000000007;
    const n = nums.length;
    const change = new Array(n + 1).fill(0);
    for (const [start, end] of requests) {
        change[start] += 1;
        change[end + 1] -= 1;
    }
    const counts = [];
    let running = 0;
    for (let i = 0; i < n; i++) {
        running += change[i];
        counts.push(running);
    }
    counts.sort((a, b) => b - a);
    const values = [...nums].sort((a, b) => b - a);
    let total = 0;
    for (let i = 0; i < n; i++) {
        total = (total + values[i] * counts[i]) % MOD;
    }
    return total;
}
