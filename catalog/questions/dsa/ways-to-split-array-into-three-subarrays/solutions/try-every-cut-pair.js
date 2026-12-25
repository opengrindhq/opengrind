/**
 * @param {number[]} nums
 * @return {number}
 */
function waysToSplit(nums) {
    const MOD = 1000000007;
    const n = nums.length;
    const prefix = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) {
        prefix[i + 1] = prefix[i] + nums[i];
    }
    const total = prefix[n];
    let ways = 0;
    for (let a = 1; a < n - 1; a++) {
        for (let b = a + 1; b < n; b++) {
            const left = prefix[a];
            const mid = prefix[b] - prefix[a];
            const right = total - prefix[b];
            if (left <= mid && mid <= right) {
                ways++;
            }
        }
    }
    return ways % MOD;
}
