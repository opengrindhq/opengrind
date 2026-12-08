/**
 * @param {number[]} nums
 * @return {number}
 */
function longestMonotonicSubarray(nums) {
    let best = 1, rising = 1, falling = 1;
    for (let i = 1; i < nums.length; i++) {
        if (nums[i] > nums[i - 1]) {
            rising++;
            falling = 1;
        } else if (nums[i] < nums[i - 1]) {
            falling++;
            rising = 1;
        } else {
            rising = 1;
            falling = 1;
        }
        best = Math.max(best, rising, falling);
    }
    return best;
}
