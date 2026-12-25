/**
 * @param {number[]} nums
 * @param {number} target
 * @return {number[]}
 */
function subarrayWithGivenSum(nums, target) {
    const n = nums.length;
    for (let start = 0; start < n; start++) {
        let total = 0;
        for (let end = start; end < n; end++) {
            total += nums[end];  // the sum of the run from start to end
            if (total === target) {
                return [start, end];
            }
        }
    }
    return [-1, -1];
}
