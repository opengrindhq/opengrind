/**
 * @param {number[]} nums
 * @return {number}
 */
function countElements(nums) {
    let lowest = Infinity, highest = -Infinity;
    for (const x of nums) {
        lowest = Math.min(lowest, x);
        highest = Math.max(highest, x);
    }
    let count = 0;
    for (const x of nums) {
        if (x > lowest && x < highest) count++;
    }
    return count;
}
