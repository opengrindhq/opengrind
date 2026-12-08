/**
 * @param {number[]} nums
 * @return {number}
 */
function incremovableSubarrayCount(nums) {
    const n = nums.length;
    // Keeping nums[:i] and nums[j + 1:] works when both are strictly increasing and the two ends fit together.
    let left = 0;
    while (left + 1 < n && nums[left] < nums[left + 1]) left++;
    if (left === n - 1) return (n * (n + 1)) / 2;
    let right = n - 1;
    while (right - 1 >= 0 && nums[right - 1] < nums[right]) right--;
    let total = 0;
    let j = 0;
    for (let i = 0; i <= left + 1; i++) {
        // The removed part is nums[i..j]. As i grows, the first valid j never moves left.
        j = Math.max(j, i, right - 1);
        while (j < n - 1 && i > 0 && !(nums[i - 1] < nums[j + 1])) j++;
        total += n - j;
    }
    return total;
}
