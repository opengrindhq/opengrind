function longestConsecutiveSubarray(arr) {
    const n = arr.length;
    let best = 0;
    for (let i = 0; i < n; i++) {
        let lo = arr[i], hi = arr[i];
        for (let j = i; j < n; j++) {
            lo = Math.min(lo, arr[j]);
            hi = Math.max(hi, arr[j]);
            if (hi - lo === j - i) best = Math.max(best, j - i + 1);
        }
    }
    return best;
}
