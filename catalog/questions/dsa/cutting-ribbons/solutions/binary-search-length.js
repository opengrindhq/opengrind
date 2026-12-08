function maxLength(ribbons, k) {
    const pieces = (x) => {
        let total = 0;
        for (const r of ribbons) total += Math.floor(r / x);
        return total;
    };
    let hi = 0;
    for (const r of ribbons) hi = Math.max(hi, r);
    let lo = 0;
    while (lo < hi) {
        const mid = Math.floor((lo + hi + 1) / 2);
        if (pieces(mid) >= k) {
            lo = mid;
        } else {
            hi = mid - 1;
        }
    }
    return lo;
}
