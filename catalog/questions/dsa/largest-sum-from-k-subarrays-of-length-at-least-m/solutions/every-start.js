/**
 * @param {number[]} nums
 * @param {number} k
 * @param {number} m
 * @return {number}
 */
function maxSum(nums, k, m) {
    const n = nums.length;
    const NEG = -1e18;
    const pre = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) pre[i + 1] = pre[i] + nums[i];
    // total[j][i]: the best total of exactly j subarrays inside the first i elements.
    const total = [new Array(n + 1).fill(0)];
    for (let j = 1; j <= k; j++) {
        total.push(new Array(n + 1).fill(NEG));
        for (let i = j * m; i <= n; i++) {
            // The last subarray ends at element i and starts right after the first s elements.
            const tries = [];
            for (let s = (j - 1) * m; s <= i - m; s++) {
                tries.push(total[j - 1][s] + pre[i] - pre[s]);
            }
            const take = Math.max(...tries);
            const skip = total[j][i - 1];
            total[j][i] = Math.max(skip, take);
        }
    }
    return total[k][n];
}
