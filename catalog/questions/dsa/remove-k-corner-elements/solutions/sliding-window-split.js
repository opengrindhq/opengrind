function maxRemainingSum(arr, k) {
    const keep = arr.length - k;
    let window = 0;
    for (let i = 0; i < keep; i++) window += arr[i];
    let best = window;
    for (let a = 1; a <= k; a++) {
        window += arr[a + keep - 1] - arr[a - 1];
        best = Math.max(best, window);
    }
    return best;
}
