function countIntersections(lines, rects) {
    let total = 0;
    for (const [x1, , x2] of rects) {
        for (const x of lines) {
            // A line on a side doesn't cross, so both comparisons are strict.
            if (x1 < x && x < x2) total += 2;
        }
    }
    return total;
}
