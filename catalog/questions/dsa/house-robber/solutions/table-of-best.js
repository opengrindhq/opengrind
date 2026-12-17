/**
 * @param {number[]} nums
 * @return {number}
 */
function rob(nums) {
    const n = nums.length;
    // best[k]: the most coins from the first k shops. No shops, no coins.
    const best = new Array(n + 1).fill(0);
    for (let k = 1; k <= n; k++) {
        const money = nums[k - 1];
        const skip = best[k - 1];
        const rest = k > 1 ? best[k - 2] : 0;  // robbing this shop rules out the one before
        const take = rest + money;
        best[k] = Math.max(take, skip);
    }
    return best[n];
}
