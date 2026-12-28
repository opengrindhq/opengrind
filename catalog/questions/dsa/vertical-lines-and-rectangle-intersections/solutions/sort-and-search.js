function countIntersections(lines, rects) {
    const xs = [...lines].sort((a, b) => a - b);

    // How many lines sit at side or left of it.
    const countUpTo = (side) => {
        let lo = 0, hi = xs.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (xs[mid] <= side) lo = mid + 1; else hi = mid;
        }
        return lo;
    };

    // How many lines sit strictly left of side.
    const countBefore = (side) => {
        let low = 0, high = xs.length;
        while (low < high) {
            const mid = (low + high) >> 1;
            if (xs[mid] < side) low = mid + 1; else high = mid;
        }
        return low;
    };

    let total = 0;
    for (const [x1, , x2] of rects) {
        // Lines on the left side are taken away, and lines on the right side are never counted.
        const upToLeft = countUpTo(x1);
        const beforeRight = countBefore(x2);
        const inside = beforeRight - upToLeft;
        total += 2 * inside;
    }
    return total;
}
