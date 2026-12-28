/**
 * @param {number[]} nums
 * @return {string}
 */
function optimalDivision(nums) {
    let result = String(nums[0]);
    if (nums.length === 1) return result;
    if (nums.length === 2) return result + '/' + nums[1];
    // Every number after the first goes inside one bracket.
    result += '/(';
    for (let i = 1; i < nums.length; i++) {
        const num = nums[i];
        if (i > 1) result += '/';
        result += num;
    }
    result += ')';
    return result;
}
