function minWindowSum(arr, k) {
    let total = 0;
    for (let i = 0; i < k; i++) total += arr[i];
    let best = total;
    for (let i = k; i < arr.length; i++) {
        total += arr[i] - arr[i - k];
        best = Math.min(best, total);
    }
    return best;
}
