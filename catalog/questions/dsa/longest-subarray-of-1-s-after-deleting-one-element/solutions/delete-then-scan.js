/**
 * @param {number[]} nums
 * @return {number}
 */
function longestSubarray(nums) {
    let best = 0;
    for (let skip = 0; skip < nums.length; skip++) {  // try removing each element in turn
        let run = 0;
        let longest = 0;  // the longest run of 1s left by this removal
        for (let k = 0; k < nums.length; k++) {
            if (k === skip) continue;  // the removed element is skipped, so the 1s on either side join up
            if (nums[k] === 1) {
                run++;
                longest = Math.max(longest, run);
            } else {
                run = 0;
            }
        }
        best = Math.max(best, longest);
    }
    return best;
}
