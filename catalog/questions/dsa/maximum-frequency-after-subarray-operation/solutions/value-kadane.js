/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function maxFrequency(nums, k) {
    let total = 0;
    const present = new Array(101).fill(false);
    for (const a of nums) {
        present[a] = true;
        if (a === k) total++;
    }
    let bestGain = 0;
    for (let v = 1; v <= 100; v++) {
        if (!present[v] || v === k) continue;
        // Score +1 for each copy of v, -1 for each copy of k, and find the best run.
        let current = 0;
        for (let i = 0; i < nums.length; i++) {
            const a = nums[i];
            if (a === v) {
                current++;
                bestGain = Math.max(bestGain, current);
            } else if (a === k && current > 0) {
                current--;
            }
        }
    }
    return total + bestGain;
}
