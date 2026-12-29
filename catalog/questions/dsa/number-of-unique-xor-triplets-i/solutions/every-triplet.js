/**
 * @param {number[]} nums
 * @return {number}
 */
function uniqueXorTriplets(nums) {
    const n = nums.length;
    const seen = new Set();
    for (let i = 0; i < n; i++) {
        for (let j = i; j < n; j++) {
            const pair = nums[i] ^ nums[j];
            for (let k = j; k < n; k++) {
                const found = pair ^ nums[k];
                seen.add(found);
            }
        }
    }
    return seen.size;
}
