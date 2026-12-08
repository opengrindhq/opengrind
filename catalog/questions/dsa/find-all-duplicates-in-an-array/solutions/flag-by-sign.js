/**
 * @param {number[]} nums
 * @return {number[]}
 */
function findDuplicates(nums) {
    const result = [];
    for (let k = 0; k < nums.length; k++) {
        const i = Math.abs(nums[k]) - 1;
        if (nums[i] < 0) {
            result.push(i + 1);
        } else {
            nums[i] = -nums[i];
        }
    }
    return result;
}
