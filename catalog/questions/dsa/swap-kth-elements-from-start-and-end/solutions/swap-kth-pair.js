function swapKthFromEnds(arr, k) {
    const n = arr.length;
    const start = k - 1, end = n - k;
    [arr[start], arr[end]] = [arr[end], arr[start]];
    return arr;
}
