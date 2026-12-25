/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number[]}
 */
function mostCompetitive(nums, k) {
    const picks = [];
    const n = nums.length;
    let start = 0; // the first position the next pick may use
    for (let slot = 0; slot < k; slot++) {
        const after = k - slot - 1; // values that must still follow this pick
        const stop = n - after;
        let best = start;
        for (let i = start + 1; i < stop; i++) {
            if (nums[i] < nums[best]) {
                best = i;
            }
        }
        picks.push(nums[best]);
        start = best + 1;
    }
    return picks;
}
