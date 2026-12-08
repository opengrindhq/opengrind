function maxMarker(counts, target) {
    let lo = 0;
    let hi = counts.reduce((a, b) => Math.max(a, b), 0);
    while (lo < hi) {
        const mid = lo + Math.floor((hi - lo + 1) / 2);
        let taken = 0;
        for (const c of counts) {
            if (c > mid) taken += c - mid;
        }
        if (taken >= target) lo = mid;
        else hi = mid - 1;
    }
    return lo;
}
