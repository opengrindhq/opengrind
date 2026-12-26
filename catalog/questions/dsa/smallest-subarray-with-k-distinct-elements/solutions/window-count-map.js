function smallestKDistinctWindow(values, k) {
    const counts = new Map();
    let left = 0;
    let best = null;
    for (let right = 0; right < values.length; right++) {
        counts.set(values[right], (counts.get(values[right]) || 0) + 1);
        while (counts.size > k) {
            const y = values[left];
            const c = counts.get(y) - 1;
            if (c === 0) counts.delete(y); else counts.set(y, c);
            left++;
        }
        if (counts.size === k) {
            while (counts.get(values[left]) > 1) {
                counts.set(values[left], counts.get(values[left]) - 1);
                left++;
            }
            const length = right - left + 1;
            if (best === null || length < best[1] - best[0] + 1) best = [left, right];
        }
    }
    return best === null ? [-1, -1] : best;
}
