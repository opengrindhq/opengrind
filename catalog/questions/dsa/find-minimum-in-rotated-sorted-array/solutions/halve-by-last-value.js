/**
 * @param {number[]} nums
 * @return {number}
 */
function findMin(nums) {
    let lo = 0, hi = nums.length - 1;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        const middle = nums[mid], last = nums[hi];
        // A drop lies between them, so the smallest value is after the middle.
        if (middle > last) lo = mid + 1;
        // The list climbs from the middle to the end of the range: nothing after the middle is smaller.
        else hi = mid;
    }
    return nums[lo];
}
