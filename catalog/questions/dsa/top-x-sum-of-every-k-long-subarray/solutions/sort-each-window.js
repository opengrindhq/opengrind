/**
 * @param {number[]} nums
 * @param {number} k
 * @param {number} x
 * @return {number[]}
 */
function findXSum(nums, k, x) {
    const result = [];
    for (let start = 0; start + k <= nums.length; start++) {
        const counts = new Map();
        for (let i = start; i < start + k; i++) counts.set(nums[i], (counts.get(nums[i]) || 0) + 1);
        // Highest count first; on equal counts, the bigger value first.
        const ranked = Array.from(counts, ([value, count]) => [count, value]);
        ranked.sort((a, b) => b[0] - a[0] || b[1] - a[1]);
        let total = 0;
        for (const [count, value] of ranked.slice(0, x)) total += count * value;
        result.push(total);
    }
    return result;
}
