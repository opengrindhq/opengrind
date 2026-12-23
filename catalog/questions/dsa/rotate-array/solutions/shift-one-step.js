/**
 * @param {number[]} nums
 * @param {number} k
 * @return {void} Do not return anything, modify nums in-place instead.
 */
function rotate(nums, k) {
    for (let move = 1; move <= k; move++) {
        const value = nums.pop(); // the last value
        nums.unshift(value); // every other value slides one place along
    }
}
