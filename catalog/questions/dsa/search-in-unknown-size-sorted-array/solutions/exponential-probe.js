function containsValue(values, k) {
    const at = (i) => (values[i] === undefined ? null : values[i]);
    const first = at(0);
    if (first === k) return 1;
    if (first > k) return 0;
    let lo = 0, hi = 1;
    while (true) {
        const value = at(hi);
        if (value === null || value >= k) break;
        lo = hi;
        hi *= 2;
    }
    while (hi - lo > 1) {
        const mid = Math.floor((lo + hi) / 2);
        const value = at(mid);
        if (value !== null && value < k) lo = mid;
        else hi = mid;
    }
    return at(hi) === k ? 1 : 0;
}
