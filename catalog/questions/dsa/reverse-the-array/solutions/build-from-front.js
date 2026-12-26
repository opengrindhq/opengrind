/**
 * @param {number[]} nums
 * @return {number[]}
 */
function reverseArray(nums) {
    const result = [];
    for (const value of nums) {
        result.unshift(value);
    }
    return result;
}
