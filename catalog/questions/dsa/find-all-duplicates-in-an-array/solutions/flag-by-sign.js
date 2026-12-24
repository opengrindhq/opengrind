/**
 * @param {number[]} nums
 * @return {number[]}
 */
function findDuplicates(nums) {
    const result = [];
    for (let k = 0; k < nums.length; k++) {
        const x = Math.abs(nums[k]);
        const i = x - 1;
        if (nums[i] < 0) {
            result.push(x);
        } else {
            nums[i] = -nums[i];
        }
    }
    return result;
}
