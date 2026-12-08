/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function maximumTop(nums, k) {
    const n = nums.length;
    if (k === 0) {
        return nums[0];
    }
    if (n === 1) {
        return k % 2 === 1 ? -1 : nums[0];
    }
    if (k > n) {
        let largest = nums[0];
        for (const v of nums) {
            largest = Math.max(largest, v);
        }
        return largest;
    }
    let best = -1;
    for (let i = 0; i < k - 1; i++) {
        best = Math.max(best, nums[i]);
    }
    if (k < n) {
        best = Math.max(best, nums[k]);
    }
    return best;
}
