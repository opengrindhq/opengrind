/**
 * @param {number[]} nums
 * @param {number} low
 * @param {number} high
 * @return {number}
 */
function countPairs(nums, low, high) {
    const n = nums.length;
    let count = 0;
    for (let i = 0; i < n - 1; i++) {
        for (let j = i + 1; j < n; j++) {
            const value = nums[i] ^ nums[j];
            if (low <= value && value <= high) count++;
        }
    }
    return count;
}
