/**
 * @param {number[]} nums
 * @param {number} k
 * @return {void} Do not return anything, modify nums in-place instead.
 */
function rotate(nums, k) {
    const n = nums.length;
    k %= n; // full turns change nothing
    reverseRange(nums, 0, n - 1); // the last k values come to the front, backwards
    reverseRange(nums, 0, k - 1);
    reverseRange(nums, k, n - 1);
}

function reverseRange(nums, start, end) {
    let i = start, j = end;
    while (i < j) {
        [nums[i], nums[j]] = [nums[j], nums[i]];
        i++;
        j--;
    }
}
