function countSmallerOrEqual(a, b) {
    const sortedB = [...b].sort((p, q) => p - q);
    const result = [];
    for (const x of a) {
        // The count for x is always between lo and hi.
        let lo = 0, hi = sortedB.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            const value = sortedB[mid];
            if (value <= x) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        const count = lo;
        result.push(count);
    }
    return result;
}
