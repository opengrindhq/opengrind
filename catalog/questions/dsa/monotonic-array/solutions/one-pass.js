/**
 * @param {number[]} nums
 * @return {boolean}
 */
function isMonotonic(nums) {
    let rose = false, fell = false;
    for (let i = 1; i < nums.length; i++) {
        if (nums[i] > nums[i - 1]) rose = true;
        else if (nums[i] < nums[i - 1]) fell = true;
        if (rose && fell) return false;
    }
    return true;
}
