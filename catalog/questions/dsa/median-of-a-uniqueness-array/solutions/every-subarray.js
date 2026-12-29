/**
 * @param {number[]} nums
 * @return {number}
 */
function medianOfUniquenessArray(nums) {
    const n = nums.length;
    const counts = [];
    for (let start = 0; start < n; start++) {
        const seen = new Set();
        for (let end = start; end < n; end++) {
            seen.add(nums[end]);
            counts.push(seen.size);
        }
    }
    const ordered = [...counts].sort((a, b) => a - b);
    // The median's place in the sorted list, counted from 1: the smaller of two middle entries.
    const place = Math.floor((ordered.length - 1) / 2) + 1;
    return ordered[place - 1];
}
