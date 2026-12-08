/**
 * @param {number[]} nums
 * @param {number} limit
 * @param {number} goal
 * @return {number}
 */
function minElements(nums, limit, goal) {
    const sum = nums.reduce((total, x) => total + x, 0);
    const gap = Math.abs(goal - sum);
    // Each new value closes at most `limit` of the gap, so round the number of values up.
    return Math.ceil(gap / limit);
}
