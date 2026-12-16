/**
 * @param {number[]} nums
 * @param {number} target
 * @return {number[]}
 */
function twoSum(nums, target) {
    const n = nums.length;
    for (let i = 0; i < n; i++) {
        for (let j = i + 1; j < n; j++) {
            const total = nums[i] + nums[j];
            if (total === target) {
                return [i, j];
            }
        }
    }
    return [];
}
