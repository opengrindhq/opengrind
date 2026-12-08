/**
 * @param {number[]} nums
 * @return {boolean}
 */
function canJump(nums) {
    const last = nums.length - 1;
    let reach = 0;
    for (let i = 0; i < nums.length; i++) {
        if (i > reach) {
            return false;
        }
        reach = Math.max(reach, i + nums[i]);
        if (reach >= last) {
            return true;
        }
    }
    return false;
}
