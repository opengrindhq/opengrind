/**
 * @param {number[]} nums
 * @param {number} k
 * @return {void} Do not return anything, modify nums in-place instead.
 */
function rotate(nums, k) {
    const n = nums.length;
    k %= n;
    reverseRange(nums, 0, n - 1);
    reverseRange(nums, 0, k - 1);
    reverseRange(nums, k, n - 1);
}

function reverseRange(a, i, j) {
    while (i < j) {
        [a[i], a[j]] = [a[j], a[i]];
        i++;
        j--;
    }
}
