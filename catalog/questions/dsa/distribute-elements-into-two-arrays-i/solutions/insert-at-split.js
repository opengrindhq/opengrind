/**
 * @param {number[]} nums
 * @return {number[]}
 */
function resultArray(nums) {
    const result = [nums[0], nums[1]];
    let split = 1; // first is the places before split, second is the rest
    for (let i = 2; i < nums.length; i++) {
        const endFirst = result[split - 1];
        const endSecond = result[result.length - 1];
        if (endFirst > endSecond) {
            result.splice(split, 0, nums[i]); // all of second slides one place right
            split++;
        } else {
            result.push(nums[i]);
        }
    }
    return result;
}
