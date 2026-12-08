function minCappingOperations(values, limit) {
    const a = [...values].sort((p, q) => p - q);
    const n = a.length;
    if (a[0] === a[n - 1]) return 0;
    const prefix = [0];
    for (const v of a) prefix.push(prefix[prefix.length - 1] + v);
    const totalAfterCap = (x) => {
        let lo = 0, hi = n;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (a[mid] <= x) lo = mid + 1;
            else hi = mid;
        }
        return prefix[lo] + x * (n - lo);
    };
    let cap = a[n - 1];
    const low = a[0];
    let ops = 0;
    while (cap > low) {
        const top = totalAfterCap(cap);
        let lo = 1, hi = cap - 1;
        while (lo < hi) {
            const mid = Math.floor((lo + hi) / 2);
            if (totalAfterCap(mid) >= top - limit) hi = mid;
            else lo = mid + 1;
        }
        cap = lo;
        ops++;
    }
    return ops;
}
