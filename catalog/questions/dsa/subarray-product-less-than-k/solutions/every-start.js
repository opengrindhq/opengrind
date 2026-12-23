/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function numSubarrayProductLessThanK(nums, k) {
    let count = 0;
    for (let start = 0; start < nums.length; start++) {
        let product = 1;
        let added = 0;
        for (let end = start; end < nums.length; end++) {
            product *= nums[end];
            if (product >= k) break;
            added++;
        }
        count += added;
    }
    return count;
}
