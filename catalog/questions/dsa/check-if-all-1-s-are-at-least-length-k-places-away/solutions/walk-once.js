/**
 * @param {number[]} nums
 * @param {number} k
 * @return {boolean}
 */
function kLengthApart(nums, k) {
    let last = -1;
    for (let i = 0; i < nums.length; i++) {
        if (nums[i] === 1) {
            if (last >= 0) {
                // The gap: the boxes between this 1 and the last one, all zeros.
                const gap = i - last - 1;
                if (gap < k) {
                    return false;
                }
            }
            last = i;
        }
    }
    return true;
}
