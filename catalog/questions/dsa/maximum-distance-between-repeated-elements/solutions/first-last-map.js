/**
 * @param {number[]} nums
 * @return {number}
 */
function maxDistance(nums) {
    const first = new Map();
    let best = 0;
    for (let i = 0; i < nums.length; i++) {
        const value = nums[i];
        if (first.has(value)) {
            const start = first.get(value);  // never overwritten, so this is the earliest copy
            const gap = i - start;
            best = Math.max(best, gap);
        } else {
            first.set(value, i);
        }
    }
    return best;
}
