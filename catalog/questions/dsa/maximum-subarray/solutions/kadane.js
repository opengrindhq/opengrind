/**
 * @param {number[]} nums
 * @return {number}
 */
function maxSubArray(nums) {
    const n = nums.length;
    let current = nums[0];  // the best total of a run that ends at number i
    let best = nums[0];
    for (let i = 1; i < n; i++) {
        // A run that ends here either extends the best run before it or starts fresh at this number.
        const extended = current + nums[i];
        current = Math.max(nums[i], extended);
        best = Math.max(best, current);
    }
    return best;
}
