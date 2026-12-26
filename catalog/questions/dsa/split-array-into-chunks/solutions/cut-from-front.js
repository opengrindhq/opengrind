/**
 * @param {number[]} nums
 * @param {number} size
 * @return {number[][]}
 */
function chunkArray(nums, size) {
    let rest = nums.slice();
    const chunks = [];
    while (rest.length > 0) {
        chunks.push(rest.slice(0, size));
        // Copies everything that is left, every time.
        rest = rest.slice(size);
    }
    return chunks;
}
