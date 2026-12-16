/**
 * @param {number[]} nums
 * @param {number} target
 * @return {number[]}
 */
function twoSum(nums, target) {
    const seen = new Map();
    for (let i = 0; i < nums.length; i++) {
        const value = nums[i];
        const need = target - value; // the only value that finishes a pair with this one
        const j = seen.get(need);
        if (j !== undefined) {
            return [j, i];
        }
        seen.set(value, i);
    }
    return [];
}
