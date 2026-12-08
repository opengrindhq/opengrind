/**
 * @param {number[]} nums
 * @return {number[][]}
 */
function findMaxMinDuplicates(nums) {
    const counts = new Map();
    let greatest = nums[0], smallest = nums[0];
    for (const value of nums) {
        counts.set(value, (counts.get(value) || 0) + 1);
        greatest = Math.max(greatest, value);
        smallest = Math.min(smallest, value);
    }
    const duplicates = [...counts.keys()].filter(v => counts.get(v) > 1).sort((a, b) => a - b);
    return [[greatest, smallest], duplicates];
}
