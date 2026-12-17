function eraseOverlapIntervals(intervals) {
    const ordered = [...intervals].sort((a, b) => a[1] - b[1]);
    let kept = 0;
    let lastEnd = -Infinity;  // nothing is kept yet, so nothing is in the way
    for (const [start, end] of ordered) {
        // Everything kept so far finishes by lastEnd, so one comparison is enough.
        if (start >= lastEnd) {
            kept++;
            lastEnd = end;
        }
    }
    const removed = ordered.length - kept;
    return removed;
}
