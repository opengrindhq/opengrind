/**
 * @param {number[]} nums
 * @return {number[]}
 */
function resultArray(nums) {
    const first = [nums[0]];
    const second = [nums[1]];
    for (let i = 2; i < nums.length; i++) {
        if (first[first.length - 1] > second[second.length - 1]) {
            first.push(nums[i]);
        } else {
            second.push(nums[i]);
        }
    }
    return first.concat(second);
}
