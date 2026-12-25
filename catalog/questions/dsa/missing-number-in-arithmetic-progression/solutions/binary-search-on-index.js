function missingNumber(arr) {
    const n = arr.length;
    const first = arr[0];
    const step = (arr[n - 1] - first) / n; // n values seen plus one missing: n steps from first to last
    let lo = 0, hi = n - 1;
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        const value = arr[mid];
        const expected = first + mid * step;
        if (value === expected) {
            lo = mid + 1; // nothing is missing up to mid
        } else {
            hi = mid; // the gap is before mid, and mid may be the first value after it
        }
    }
    return first + lo * step;
}
