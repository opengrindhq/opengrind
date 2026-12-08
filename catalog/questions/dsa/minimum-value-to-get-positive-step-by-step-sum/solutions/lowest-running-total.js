/**
 * @param {number[]} nums
 * @return {number}
 */
function minStartValue(nums) {
    let total = 0;
    let lowest = 0;
    for (const value of nums) {
        total += value;
        lowest = Math.min(lowest, total);
    }
    return 1 - lowest;
}
