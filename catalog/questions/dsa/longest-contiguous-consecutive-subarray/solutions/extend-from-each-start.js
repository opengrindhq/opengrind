function longestConsecutiveSubarray(arr) {
    const n = arr.length;
    let best = 0;
    for (let i = 0; i < n; i++) {
        let lo = arr[i], hi = arr[i];
        for (let j = i; j < n; j++) {
            const value = arr[j];
            lo = Math.min(lo, value);
            hi = Math.max(hi, value);
            const places = hi - lo + 1;
            const length = j - i + 1;
            if (places === length) best = Math.max(best, length);
        }
    }
    return best;
}
