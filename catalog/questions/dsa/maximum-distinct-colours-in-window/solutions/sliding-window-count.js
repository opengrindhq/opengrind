function maxDistinctColours(colours, k) {
    const counts = new Map();
    let best = 0;
    for (let i = 0; i < colours.length; i++) {
        counts.set(colours[i], (counts.get(colours[i]) || 0) + 1);
        if (i >= k) {
            const old = colours[i - k];
            const left = counts.get(old) - 1;
            if (left === 0) counts.delete(old);
            else counts.set(old, left);
        }
        if (i >= k - 1) best = Math.max(best, Math.min(k, counts.size + 1));
    }
    return best;
}
