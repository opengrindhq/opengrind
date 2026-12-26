function peakIndexInMountainArray(arr) {
    let lo = 0, hi = arr.length - 1;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        const value = arr[mid], after = arr[mid + 1];
        if (value < after) {
            lo = mid + 1;  // still climbing: the peak is after mid
        } else {
            hi = mid;  // falling: mid may be the peak, so keep it
        }
    }
    return lo;
}
