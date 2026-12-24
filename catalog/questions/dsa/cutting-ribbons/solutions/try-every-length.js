function maxLength(ribbons, k) {
    let longest = 0;
    for (const r of ribbons) longest = Math.max(longest, r);
    // From the longest ribbon down: the first length that gives k pieces is the longest that does.
    for (let x = longest; x > 0; x--) {
        let total = 0;
        for (const r of ribbons) total += Math.floor(r / x);
        if (total >= k) return x;
    }
    return 0;
}
