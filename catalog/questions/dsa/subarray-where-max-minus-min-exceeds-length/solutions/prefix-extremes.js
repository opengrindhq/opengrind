function findSubarray(arr) {
    const n = arr.length;
    let lo = 0, hi = 0;
    for (let j = 1; j < n; j++) {
        if (arr[j] - j - (arr[lo] - lo) >= 2) return [lo + 1, j + 1];
        if (arr[hi] + hi - (arr[j] + j) >= 2) return [hi + 1, j + 1];
        if (arr[j] - j < arr[lo] - lo) lo = j;
        if (arr[j] + j > arr[hi] + hi) hi = j;
    }
    return [-1, -1];
}
