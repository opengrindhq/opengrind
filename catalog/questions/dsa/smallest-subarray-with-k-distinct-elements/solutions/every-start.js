function smallestKDistinctWindow(values, k) {
    let best = null;
    const n = values.length;
    for (let left = 0; left < n; left++) {
        const seen = new Set();
        for (let right = left; right < n; right++) {
            seen.add(values[right]);
            if (seen.size === k) {
                const length = right - left + 1;
                if (best === null || length < best[1] - best[0] + 1) best = [left, right];
                break;
            }
        }
    }
    return best === null ? [-1, -1] : best;
}
