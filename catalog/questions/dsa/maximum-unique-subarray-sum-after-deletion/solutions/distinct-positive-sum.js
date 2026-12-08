/**
 * @param {number[]} nums
 * @return {number}
 */
function maxSum(nums) {
    const best = Math.max(...nums);
    if (best <= 0) {
        return best;
    }
    const positive = new Set(nums.filter((value) => value > 0));
    let sum = 0;
    for (const value of positive) {
        sum += value;
    }
    return sum;
}
