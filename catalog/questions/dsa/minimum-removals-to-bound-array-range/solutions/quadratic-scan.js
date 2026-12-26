function minRemovals(arr, k) {
    const values = [...arr].sort((a, b) => a - b);
    const n = values.length;
    let best = 0;
    for (let left = 0; left < n; left++) {
        for (let right = left; right < n; right++) {
            // How far the value at right is above the start.
            const above = values[right] - values[left];
            if (above > k) {
                break;
            }
            const kept = right - left + 1;
            best = Math.max(best, kept);
        }
    }
    return n - best;
}
