/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function findPairs(nums, k) {
    const pairs = new Set();
    for (let i = 0; i + 1 < nums.length; i++) {
        for (let j = i + 1; j < nums.length; j++) {
            const low = Math.min(nums[i], nums[j]);
            const high = Math.max(nums[i], nums[j]);
            const gap = high - low;
            if (gap === k) {
                // Smaller value first, so a repeat is the same entry and the set drops it.
                pairs.add(`${low},${high}`);
            }
        }
    }
    return pairs.size;
}
