function findMin(nums) {
    let lo = 0, hi = nums.length - 1;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        const middle = nums[mid], last = nums[hi];
        if (middle < last) {
            // The list never steps down from the middle to hi: nothing after the middle is smaller.
            hi = mid;
        } else if (middle > last) {
            // The drop lies between them, so the smallest value is after the middle.
            lo = mid + 1;
        } else {
            // A tie: the drop could be on either side, but the middle keeps a copy of the last value.
            hi--;
        }
    }
    return nums[lo];
}
