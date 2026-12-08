/**
 * @param {number[]} nums
 * @return {number}
 */
function longestSubarray(nums) {
    const top = Math.max(...nums);
    let best = 0, run = 0;
    for (const x of nums) {
        run = x === top ? run + 1 : 0;
        best = Math.max(best, run);
    }
    return best;
}
