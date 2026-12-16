/**
 * @param {number[]} nums
 * @param {number} target
 * @return {number}
 */
function search(nums, target) {
    let lo = 0, hi = nums.length - 1;
    while (lo <= hi) {
        const mid = Math.floor((lo + hi) / 2);
        const first = nums[lo], middle = nums[mid], last = nums[hi];
        if (middle === target) return mid;
        if (first <= middle) {
            // The left side is in increasing order: keep it only if the target lies inside it.
            if (first <= target && target < middle) hi = mid - 1;
            else lo = mid + 1;
        } else {
            // The right side is in increasing order: keep it only if the target lies inside it.
            if (middle < target && target <= last) lo = mid + 1;
            else hi = mid - 1;
        }
    }
    return -1;
}
