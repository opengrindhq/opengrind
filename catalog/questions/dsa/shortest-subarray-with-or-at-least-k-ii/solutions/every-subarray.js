/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function minimumSubarrayLength(nums, k) {
    let best = -1;
    const n = nums.length;
    for (let start = 0; start < n; start++) {
        let current = 0;
        for (let end = start; end < n; end++) {
            current |= nums[end];
            if (current >= k) {
                const length = end - start + 1;
                if (best === -1 || length < best) {
                    best = length;
                }
                // The OR never falls as the run grows, so this is the shortest good run from this start.
                break;
            }
        }
    }
    return best;
}
