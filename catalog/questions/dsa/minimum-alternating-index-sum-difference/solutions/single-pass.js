/**
 * @param {number[]} nums
 * @return {number}
 */
function minAlternatingDiff(nums) {
    let diff = 0;
    for (let i = 0; i < nums.length; i++) {
        diff += i % 2 === 1 ? nums[i] : -nums[i];
    }
    return Math.min(diff, -diff);
}
