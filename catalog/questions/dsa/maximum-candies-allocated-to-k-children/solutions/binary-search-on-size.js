function maximumCandies(candies, k) {
    let lo = 0, hi = 0;  // lo is 0 (no size works yet) or a size that works
    for (const c of candies) {
        if (c > hi) hi = c;
    }
    while (lo < hi) {
        const mid = Math.floor((lo + hi + 1) / 2);  // rounded up, so mid is always above lo
        let shares = 0;
        for (const c of candies) shares += Math.floor(c / mid);
        if (shares >= k) {
            lo = mid;  // mid works; it may still be the largest, but no smaller size is
        } else {
            hi = mid - 1;  // mid gives too few, so every larger size does too
        }
    }
    return lo;
}
