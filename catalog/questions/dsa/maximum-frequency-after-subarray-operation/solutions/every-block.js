/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function maxFrequency(nums, k) {
    let total = 0;
    for (const a of nums) {
        if (a === k) total++;
    }
    let best = total;
    const values = new Set(nums);  // the values worth turning into k
    values.delete(k);
    const n = nums.length;
    for (let start = 0; start < n; start++) {
        const counts = new Array(101).fill(0);
        let startBest = 0;  // the most copies of k any block from this start leaves
        for (let end = start; end < n; end++) {
            counts[nums[end]]++;
            for (const v of values) {
                startBest = Math.max(startBest, total - counts[k] + counts[v]);
            }
        }
        best = Math.max(best, startBest);
    }
    return best;
}
