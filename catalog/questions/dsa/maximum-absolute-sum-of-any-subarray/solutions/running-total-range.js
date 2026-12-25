/**
 * @param {number[]} nums
 * @return {number}
 */
function maxAbsoluteSum(nums) {
    let total = 0, highest = 0, lowest = 0, gap = 0;
    for (const x of nums) {
        total += x;
        highest = Math.max(highest, total);
        lowest = Math.min(lowest, total);
        gap = highest - lowest;
    }
    return gap;
}
