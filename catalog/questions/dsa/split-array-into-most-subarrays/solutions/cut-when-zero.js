/**
 * @param {number[]} nums
 * @return {number}
 */
function maxSubarrays(nums) {
    let count = 0;
    let current = -1;  // all bits set: the AND of an empty piece
    for (const x of nums) {
        const score = current & x;  // what the open piece scores once x joins it
        if (score === 0) {
            count++;
            current = -1;
        } else {
            current = score;
        }
    }
    return Math.max(count, 1);  // an unfinished tail joins the last closed piece
}
