/**
 * @param {number[]} nums
 * @return {number}
 */
function maxDistance(nums) {
    const first = new Map();
    let best = 0;
    for (let i = 0; i < nums.length; i++) {
        const value = nums[i];
        if (!first.has(value)) {
            first.set(value, i);  // written once, so it stays the earliest copy
        }
        const start = first.get(value);
        const gap = i - start;  // 0 when this is the first copy
        best = Math.max(best, gap);
    }
    return best;
}
