/**
 * @param {number[]} nums
 * @return {number}
 */
function minSwaps(nums) {
    // Count the ones in every place the block could go, from scratch each time.
    const n = nums.length;
    let ones = 0;
    for (const x of nums) ones += x;
    let best = 0;
    for (let start = 0; start < n; start++) {
        let inside = 0;
        for (let j = 0; j < ones; j++) {
            const i = (start + j) % n;
            inside += nums[i];
        }
        best = Math.max(best, inside);
    }
    return ones - best;
}
