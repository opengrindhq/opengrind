/**
 * @param {number[]} nums
 * @return {boolean}
 */
function isMonotonic(nums) {
    let rose = false, fell = false;
    for (let i = 1; i < nums.length; i++) {
        const prev = nums[i - 1], cur = nums[i];
        if (cur > prev) rose = true;
        else if (cur < prev) fell = true;
        if (rose && fell) return false;
    }
    return true;
}
