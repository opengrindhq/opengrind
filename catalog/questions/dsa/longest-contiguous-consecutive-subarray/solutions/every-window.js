function longestConsecutiveSubarray(arr) {
    const n = arr.length;
    let best = 0;
    for (let i = 0; i < n; i++) {
        for (let j = i; j < n; j++) {
            let lo = arr[i], hi = arr[i];
            for (let k = i; k <= j; k++) {
                lo = Math.min(lo, arr[k]);
                hi = Math.max(hi, arr[k]);
            }
            const places = hi - lo + 1;
            const length = j - i + 1;
            if (places === length) best = Math.max(best, length);
        }
    }
    return best;
}
