function missingNumber(arr) {
    const first = arr[0];
    const n = arr.length;
    const step = (arr[n - 1] - first) / n;
    let lo = 0, hi = n - 1;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        if (arr[mid] === first + mid * step) {
            lo = mid + 1;
        } else {
            hi = mid;
        }
    }
    return first + lo * step;
}
