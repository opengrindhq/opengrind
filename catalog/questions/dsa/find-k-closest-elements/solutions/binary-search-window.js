function findClosestElements(arr, k, x) {
    let lo = 0, hi = arr.length - k;
    while (lo < hi) {
        const mid = (lo + hi) >> 1;
        const first = arr[mid];
        const after = arr[mid + k];
        // No abs: when both values are equal and below x, the search must move right.
        const firstGap = x - first;
        const afterGap = after - x;
        if (firstGap > afterGap) {
            lo = mid + 1;
        } else {
            hi = mid;
        }
    }
    return arr.slice(lo, lo + k);
}
