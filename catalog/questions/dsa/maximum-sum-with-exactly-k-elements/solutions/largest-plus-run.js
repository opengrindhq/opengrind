/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function maximizeSum(nums, k) {
    const largest = Math.max(...nums);
    // Each round picks the current largest, which is the value put back the round before.
    return largest * k + (k * (k - 1)) / 2;
}
