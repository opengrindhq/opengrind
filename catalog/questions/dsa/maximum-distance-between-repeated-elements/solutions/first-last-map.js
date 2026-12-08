/**
 * @param {number[]} nums
 * @return {number}
 */
function maxDistance(nums) {
    const first = new Map();
    let best = 0;
    for (let i = 0; i < nums.length; i++) {
        if (first.has(nums[i])) {
            best = Math.max(best, i - first.get(nums[i]));
        } else {
            first.set(nums[i], i);
        }
    }
    return best;
}
