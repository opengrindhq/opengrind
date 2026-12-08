function findLargeIndex(reader) {
    let lo = 0;
    let hi = reader.length() - 1;
    while (lo < hi) {
        const length = hi - lo + 1;
        const half = Math.floor(length / 2);
        if (length % 2 === 0) {
            const leftEnd = lo + half - 1;
            if (reader.compareSub(lo, leftEnd, leftEnd + 1, hi) > 0) {
                hi = leftEnd;
            } else {
                lo = leftEnd + 1;
            }
        } else {
            // The middle position is left out, so the two halves are the same size.
            const mid = lo + half;
            const c = reader.compareSub(lo, mid - 1, mid + 1, hi);
            if (c === 0) return mid;
            if (c > 0) {
                hi = mid - 1;
            } else {
                lo = mid + 1;
            }
        }
    }
    return lo;
}
