/**
 * @param {number[]} nums
 * @return {number[]}
 */
function reverseArray(nums) {
    let left = 0, right = nums.length - 1;
    while (left < right) {
        [nums[left], nums[right]] = [nums[right], nums[left]];
        left++;
        right--;
    }
    return nums;
}
