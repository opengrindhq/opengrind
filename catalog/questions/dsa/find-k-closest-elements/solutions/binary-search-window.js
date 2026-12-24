function findClosestElements(arr, k, x) {
    let lo = 0, hi = arr.length - k;
    while (lo < hi) {
        const mid = (lo + hi) >> 1;
        const first = arr[mid];
        const after = arr[mid + k];
        const firstGap = Math.abs(x - first);
        const afterGap = Math.abs(after - x);
        if (firstGap > afterGap) {
            lo = mid + 1;
        } else {
            hi = mid;
        }
    }
    return arr.slice(lo, lo + k);
}
