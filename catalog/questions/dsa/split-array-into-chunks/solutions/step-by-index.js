/**
 * @param {number[]} nums
 * @param {number} size
 * @return {number[][]}
 */
function chunkArray(nums, size) {
    const n = nums.length;
    const chunks = [];
    for (let start = 0; start < n; start += size) {
        // The last chunk may reach past the array, so its end is the length.
        const end = Math.min(start + size, n);
        chunks.push(nums.slice(start, end));
    }
    return chunks;
}
