/**
 * @param {number[]} nums
 * @return {number}
 */
function minimumRightShifts(nums) {
    const n = nums.length;
    // Positions where a value is bigger than the one after it, wrapping from the last value to the first.
    const breaks = [];
    for (let i = 0; i < n; i++) {
        if (nums[i] > nums[(i + 1) % n]) breaks.push(i);
    }
    if (breaks.length === 0) return 0;
    if (breaks.length > 1) return -1;
    // The smallest value sits right after the single break and must travel to index 0.
    return n - 1 - breaks[0];
}
