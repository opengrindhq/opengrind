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
        inside += nums[(start + ones - 1) % n] - nums[start - 1];
        best = Math.max(best, inside);
    }
    return ones - best;
}
