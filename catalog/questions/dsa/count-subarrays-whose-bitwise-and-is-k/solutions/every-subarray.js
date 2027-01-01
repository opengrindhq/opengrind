/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function countSubarrays(nums, k) {
    let total = 0;
    for (let start = 0; start < nums.length; start++) {
        let acc = nums[start];
        for (let end = start; end < nums.length; end++) {
            acc &= nums[end];
            if (acc === k) total++;
        }
    }
    return total;
}
