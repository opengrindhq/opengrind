function maxLength(ribbons, k) {
    let lo = 0, hi = 0;  // lo is 0 (no length works yet) or a length that works
    for (const r of ribbons) hi = Math.max(hi, r);
    while (lo < hi) {
        const mid = Math.floor((lo + hi + 1) / 2);  // rounded up, so mid is always above lo
        let total = 0;
        for (const r of ribbons) total += Math.floor(r / mid);
        if (total >= k) {
            lo = mid;  // mid works, so every shorter length does too; mid may still be the longest
        } else {
            hi = mid - 1;  // mid gives too few, so every longer length does too
        }
    }
    return lo;
}
