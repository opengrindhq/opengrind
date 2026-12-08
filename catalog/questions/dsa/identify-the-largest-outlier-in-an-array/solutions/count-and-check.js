function getLargestOutlier(nums) {
    const counts = new Map();
    let total = 0;
    for (const x of nums) {
        counts.set(x, (counts.get(x) || 0) + 1);
        total += x;
    }
    let best = null;
    for (const [t, c] of counts) {
        // If t is the sum element, the outlier is forced to be total - 2t and must be another element.
        const outlier = total - 2 * t;
        if (counts.has(outlier) && (outlier !== t || c >= 2)) {
            if (best === null || outlier > best) best = outlier;
        }
    }
    return best;
}
