function findClosestElements(arr, k, x) {
    let lo = 0, hi = arr.length - k;
    while (lo < hi) {
        const mid = (lo + hi) >> 1;
        if (Math.abs(x - arr[mid]) > Math.abs(arr[mid + k] - x)) {
            lo = mid + 1;
        } else {
            hi = mid;
        }
    }
    return arr.slice(lo, lo + k);
}
