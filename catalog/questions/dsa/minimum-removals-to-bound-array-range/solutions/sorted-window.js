function minRemovals(arr, k) {
    const values = [...arr].sort((a, b) => a - b);
    const n = values.length;
    let best = 0;
    let right = 0;
    for (let left = 0; left < n; left++) {
        while (right < n && values[right] - values[left] <= k) {
            right++;
        }
        best = Math.max(best, right - left);
    }
    return n - best;
}
