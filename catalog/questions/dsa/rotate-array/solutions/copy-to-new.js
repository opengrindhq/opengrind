/**
 * @param {number[]} nums
 * @param {number} k
 * @return {void} Do not return anything, modify nums in-place instead.
 */
function rotate(nums, k) {
    const n = nums.length;
    const shifted = new Array(n).fill(0);
    for (let i = 0; i < n; i++) {
        const target = i + k;
        const place = target % n; // past the end, carry on from the front
        shifted[place] = nums[i];
    }
    for (let i = 0; i < n; i++) {
        nums[i] = shifted[i];
    }
}
