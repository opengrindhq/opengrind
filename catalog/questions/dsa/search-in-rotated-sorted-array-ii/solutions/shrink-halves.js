/**
 * @param {number[]} nums
 * @param {number} target
 * @return {boolean}
 */
function search(nums, target) {
    let low = 0, high = nums.length - 1;
    while (low <= high) {
        const mid = Math.floor((low + high) / 2);
        const first = nums[low], middle = nums[mid], last = nums[high];
        if (middle === target) return true;
        if (first === middle) {
            // A tie hides which half is in order. The left end is not the target either, so drop only that.
            low++;
        } else if (first < middle) {
            // The left half is in order: keep it only if the target lies in its range.
            if (first <= target && target < middle) {
                high = mid - 1;
            } else {
                low = mid + 1;
            }
        } else {
            // The right half is in order: keep it only if the target lies in its range.
            if (middle < target && target <= last) {
                low = mid + 1;
            } else {
                high = mid - 1;
            }
        }
    }
    return false;
}
