function countTrapezoids(points) {
    // Segments grouped by direction, then by the line they sit on.
    const lines = new Map();
    // Segments grouped by middle (the ends added up), then by direction.
    const mids = new Map();
    const gcd = (a, b) => (b === 0 ? a : gcd(b, a % b));
    const n = points.length;
    for (let i = 0; i < n - 1; i++) {
        const [x1, y1] = points[i];
        for (let j = i + 1; j < n; j++) {
            const [x2, y2] = points[j];
            let across = x2 - x1, up = y2 - y1;
            // Point every segment to the right, or straight up.
            if (across < 0 || (across === 0 && up < 0)) {
                across = -across;
                up = -up;
            }
            const g = gcd(Math.abs(across), Math.abs(up));
            across /= g;
            up /= g;
            const way = `${across},${up}`;
            // Every point on the line through (x1, y1) with this direction gives the same value here.
            const line = up * x1 - across * y1;
            if (!lines.has(way)) lines.set(way, new Map());
            const byLine = lines.get(way);
            byLine.set(line, (byLine.get(line) || 0) + 1);
            const mid = `${x1 + x2},${y1 + y2}`;
            if (!mids.has(mid)) mids.set(mid, new Map());
            const wayCounts = mids.get(mid);
            wayCounts.set(way, (wayCounts.get(way) || 0) + 1);
        }
    }
    let counted = 0;
    // Two segments with one direction on different lines are the parallel sides of a shape.
    for (const lineCounts of lines.values()) {
        let segments = 0, sameLine = 0;
        for (const k of lineCounts.values()) {
            segments += k;
            sameLine += k * k;
        }
        const pairs = (segments * segments - sameLine) / 2;
        counted += pairs;
    }
    // Two segments that cross at one middle are a parallelogram's diagonals. It was counted twice.
    let total = counted;
    for (const wayCounts of mids.values()) {
        let crossing = 0, sameWay = 0;
        for (const k of wayCounts.values()) {
            crossing += k;
            sameWay += k * k;
        }
        const extra = (crossing * crossing - sameWay) / 2;
        total -= extra;
    }
    return total;
}
