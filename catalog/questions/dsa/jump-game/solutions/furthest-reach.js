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
        const far = i + nums[i];  // where the longest jump from here lands
        reach = Math.max(reach, far);
        if (reach >= last) {
            return true;
        }
    }
    return false;
}
