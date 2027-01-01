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
    const lastStart = left + 1; // starting later would keep a front that stops rising
    let right = n - 1;
    while (right - 1 >= 0 && nums[right - 1] < nums[right]) right--;
    const firstEnd = right - 1; // ending earlier would keep a back that doesn't rise
    let total = 0;
    let j = firstEnd;
    for (let i = 0; i <= lastStart; i++) {
        // The removed part is nums[i..j]. As i grows, the first valid j never moves left.
        j = Math.max(j, i);
        if (i > 0) {
            const lastKept = nums[i - 1]; // the front's last value must be below the back's first
            while (j < n - 1 && lastKept >= nums[j + 1]) j++;
        }
        const works = n - j;
        total += works;
    }
    return total;
}
