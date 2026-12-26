/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function maximizeSum(nums, k) {
    let largest = 0;
    for (const x of nums) {
        largest = Math.max(largest, x);
    }
    // Each round picks the current largest, which is the value put back the round before.
    return largest * k + (k * (k - 1)) / 2;
}
