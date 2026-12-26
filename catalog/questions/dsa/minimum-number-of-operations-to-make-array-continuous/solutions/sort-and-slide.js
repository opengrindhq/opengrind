/**
 * @param {number[]} nums
 * @return {number}
 */
function minOperations(nums) {
    const n = nums.length;
    const values = [...new Set(nums)].sort((a, b) => a - b);
    let best = 0, right = 0;
    for (let left = 0; left < values.length; left++) {
        const low = values[left];
        const high = low + n - 1;  // n numbers in a row, counting low itself
        // A later start reaches at least as far, so right carries on from where it was.
        while (right < values.length && values[right] <= high) right++;
        const kept = right - left;
        best = Math.max(best, kept);
    }
    return n - best;
}
