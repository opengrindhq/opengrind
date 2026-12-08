/**
 * @param {number[]} nums
 * @param {number} k
 * @return {boolean}
 */
function kLengthApart(nums, k) {
    let last = -1;
    for (let i = 0; i < nums.length; i++) {
        if (nums[i] === 1) {
            // Zeros between this 1 and the previous one: their positions minus one.
            if (last >= 0 && i - last - 1 < k) {
                return false;
            }
            last = i;
        }
    }
    return true;
}
