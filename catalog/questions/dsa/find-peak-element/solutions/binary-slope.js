/**
 * @param {number[]} nums
 * @return {number}
 */
function findPeakElement(nums) {
    let lo = 0, hi = nums.length - 1;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        const value = nums[mid], after = nums[mid + 1];
        if (value < after) {
            lo = mid + 1;  // a climb: a peak lies after mid
        } else {
            hi = mid;  // a fall: mid may be the peak, so keep it
        }
    }
    return lo;
}
