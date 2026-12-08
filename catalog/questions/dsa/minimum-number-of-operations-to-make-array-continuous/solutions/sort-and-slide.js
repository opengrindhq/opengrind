/**
 * @param {number[]} nums
 * @return {number}
 */
function minOperations(nums) {
    const n = nums.length;
    const values = [...new Set(nums)].sort((a, b) => a - b);
    let best = 0, right = 0;
    for (let left = 0; left < values.length; left++) {
        // Stretch the run to the right while its span still fits in n values.
        while (right < values.length && values[right] - values[left] <= n - 1) right++;
        best = Math.max(best, right - left);
    }
    return n - best;
}
