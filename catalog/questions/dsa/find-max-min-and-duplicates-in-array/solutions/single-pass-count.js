/**
 * @param {number[]} nums
 * @return {number[][]}
 */
function findMaxMinDuplicates(nums) {
    const counts = new Map();
    let greatest = nums[0], smallest = nums[0];
    for (const value of nums) {
        const copies = (counts.get(value) || 0) + 1;
        counts.set(value, copies);
        greatest = Math.max(greatest, value);
        smallest = Math.min(smallest, value);
    }
    const duplicates = [];
    for (const [value, count] of counts) {
        if (count > 1) duplicates.push(value);
    }
    duplicates.sort((a, b) => a - b);
    return [[greatest, smallest], duplicates];
}
