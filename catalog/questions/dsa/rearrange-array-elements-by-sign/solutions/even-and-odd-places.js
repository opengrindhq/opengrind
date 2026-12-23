/**
 * @param {number[]} nums
 * @return {number[]}
 */
function rearrangeArray(nums) {
    const result = new Array(nums.length).fill(0);
    let even = 0;  // the next free even place, for a positive value
    let odd = 1;   // the next free odd place, for a negative value
    for (let i = 0; i < nums.length; i++) {
        if (nums[i] > 0) {
            result[even] = nums[i];
            even += 2;
        } else {
            result[odd] = nums[i];
            odd += 2;
        }
    }
    return result;
}
