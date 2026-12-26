/**
 * @param {number[]} nums
 * @param {number} k
 * @return {boolean}
 */
function kLengthApart(nums, k) {
    const ones = [];
    for (let i = 0; i < nums.length; i++) {
        if (nums[i] === 1) {
            ones.push(i);
        }
    }
    for (let a = 0; a < ones.length; a++) {
        for (let b = a + 1; b < ones.length; b++) {
            const first = ones[a];
            const second = ones[b];
            // The gap: the boxes between these two 1s.
            const gap = second - first - 1;
            if (gap < k) {
                return false;
            }
        }
    }
    return true;
}
