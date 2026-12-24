/**
 * @param {number[]} nums
 * @return {number}
 */
function minSwaps(nums) {
    const n = nums.length;
    let ones = 0;
    for (const x of nums) ones += x;
    if (ones === 0) return 0;
    let inside = 0;
    for (let i = 0; i < ones; i++) inside += nums[i];
    let best = inside;
    for (let start = 1; start < n; start++) {
        // The window moves one step: one position joins at its end, and the one before its start leaves.
        const end = (start + ones - 1) % n;
        const entering = nums[end];
        const leaving = nums[start - 1];
        inside += entering - leaving;
        best = Math.max(best, inside);
    }
    return ones - best;
}
