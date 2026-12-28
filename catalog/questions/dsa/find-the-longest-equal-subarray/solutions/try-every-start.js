/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function longestEqualSubarray(nums, k) {
    let best = 0;
    for (let start = 0; start < nums.length; start++) {
        const value = nums[start];
        let deleted = 0;
        for (let end = start; end < nums.length; end++) {
            if (nums[end] !== value) {
                deleted++;
                if (deleted > k) break;
            }
            const kept = end - start + 1 - deleted;
            best = Math.max(best, kept);
        }
    }
    return best;
}
