/**
 * @param {number[]} nums
 * @return {number}
 */
function maxXorAfterClearing(nums) {
    let best = 0;
    for (const value of nums) {
        best |= value;
    }
    return best;
}
