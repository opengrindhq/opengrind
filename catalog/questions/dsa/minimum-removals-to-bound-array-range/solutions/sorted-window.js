function minRemovals(arr, k) {
    const values = [...arr].sort((a, b) => a - b);
    const n = values.length;
    let best = 0;
    let right = 0;
    for (let left = 0; left < n; left++) {
        // right is one past the last value at most k above values[left].
        while (right < n && values[right] - values[left] <= k) {
            right++;
        }
        const kept = right - left;
        best = Math.max(best, kept);
    }
    return n - best;
}
