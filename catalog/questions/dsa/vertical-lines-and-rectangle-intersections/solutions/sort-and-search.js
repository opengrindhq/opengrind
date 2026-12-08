function countIntersections(lines, rects) {
    const xs = [...lines].sort((a, b) => a - b);
    const lowerBound = (v) => {
        let lo = 0, hi = xs.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (xs[mid] < v) lo = mid + 1; else hi = mid;
        }
        return lo;
    };
    const upperBound = (v) => {
        let lo = 0, hi = xs.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (xs[mid] <= v) lo = mid + 1; else hi = mid;
        }
        return lo;
    };
    let total = 0;
    for (const r of rects) {
        total += 2 * (lowerBound(r[2]) - upperBound(r[0]));
    }
    return total;
}
