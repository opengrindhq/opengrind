/**
 * @param {number[]} nums
 * @param {number} size
 * @return {number[][]}
 */
function chunkArray(nums, size) {
    const chunks = [];
    for (let start = 0; start < nums.length; start += size) {
        // slice clips the end at the array's length.
        chunks.push(nums.slice(start, start + size));
    }
    return chunks;
}
