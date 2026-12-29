function minMaxGap(values, k) {
    const n = values.length;
    const kept = n - k; // how many values stay
    const gaps = [];
    for (let i = 0; i + 1 < n; i++) gaps.push(values[i + 1] - values[i]);
    let best = Infinity;
    for (let start = 0; start <= k; start++) {
        const end = start + kept - 1; // keep values[start..end]
        let largest = gaps[start];
        for (let i = start + 1; i < end; i++) largest = Math.max(largest, gaps[i]);
        best = Math.min(best, largest);
    }
    return best;
}
