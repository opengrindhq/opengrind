/**
 * @param {number[]} nums
 * @return {number}
 */
function maxAlternatingSum(nums) {
    let even = 0;           // best score with an even number of picks; the next pick is added
    let odd = -Infinity;    // best score with an odd number of picks; the next pick is taken away
    for (const x of nums) {
        // Work out both picks from the scores before x, then update.
        const added = even + x;
        const subtracted = odd - x;
        even = Math.max(even, subtracted);
        odd = Math.max(odd, added);
    }
    return Math.max(even, odd);
}
