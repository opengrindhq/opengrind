/**
 * @param {number[]} nums
 * @return {number[]}
 */
function resultArray(nums) {
    const first = [nums[0]];
    const second = [nums[1]];
    for (let i = 2; i < nums.length; i++) {
        const endFirst = first[first.length - 1];
        const endSecond = second[second.length - 1];
        if (endFirst > endSecond) {
            first.push(nums[i]);
        } else {
            second.push(nums[i]);
        }
    }
    const result = first.concat(second);
    return result;
}
