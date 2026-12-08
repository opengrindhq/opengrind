function findLarge(reader) {
    let lo = 0;
    let hi = reader.length() - 1;
    while (lo < hi) {
        const n = hi - lo + 1;
        const half = Math.floor(n / 2);
        const middle = n % 2;
        const c = reader.compareSub(lo, lo + half - 1, lo + half + middle, hi);
        if (c === 0) return lo + half;
        if (c > 0) hi = lo + half - 1;
        else lo = lo + half + middle;
    }
    return lo;
}
