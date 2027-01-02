/**
 * @param {number[]} nums
 * @return {number}
 */
function maxDistance(nums) {
    const n = nums.length;
    let best = 0;
    for (let left = 0; left < n; left++) {
        let last = left;  // the farthest position so far that holds the same value
        for (let right = left + 1; right < n; right++) {
            if (nums[right] === nums[left]) {
                last = right;
            }
        }
        const gap = last - left;
        best = Math.max(best, gap);
    }
    return best;
}
