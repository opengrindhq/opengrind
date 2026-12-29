/**
 * @param {number[]} nums
 * @param {number} x
 * @return {number}
 */
function minAbsoluteDifference(nums, x) {
    const gap = Math.max(x, 1); // a position never pairs with itself
    let best = Infinity;
    const n = nums.length;
    for (let i = 0; i < n; i++) {
        const first = i + gap; // the first position far enough after i
        for (let j = first; j < n; j++) {
            best = Math.min(best, Math.abs(nums[i] - nums[j]));
        }
    }
    return best;
}
