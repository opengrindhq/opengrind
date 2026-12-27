/**
 * @param {number[]} nums
 * @return {number}
 */
function maxIncreasingSubarrays(nums) {
    const n = nums.length;
    let best = 0;
    for (let a = 0; a < n; a++) {
        // longest: the largest k that works when the first block starts at position a.
        let longest = 0;
        for (let k = 1; k <= n; k++) {
            const b = a + k;
            if (b + k > n) {
                break;
            }
            const firstOk = rises(nums, a, k);
            const secondOk = rises(nums, b, k);
            if (firstOk && secondOk) {
                longest = k;
            }
        }
        best = Math.max(best, longest);
    }
    return best;
}

// Is each number in the block larger than the one before it?
function rises(nums, start, k) {
    for (let t = start; t < start + k - 1; t++) {
        if (nums[t] >= nums[t + 1]) {
            return false;
        }
    }
    return true;
}
