/**
 * @param {number[]} nums
 * @return {number[]}
 */
function reverseArray(nums) {
    let left = 0, right = nums.length - 1;
    while (left < right) {
        const first = nums[left], last = nums[right];
        nums[left] = last;
        nums[right] = first;
        left++;
        right--;
    }
    return nums;
}
