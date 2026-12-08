function countSmallerOrEqual(a, b) {
    const sortedB = [...b].sort((p, q) => p - q);
    const result = [];
    for (const x of a) {
        let lo = 0, hi = sortedB.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (sortedB[mid] <= x) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        result.push(lo);
    }
    return result;
}
