function findIsolated(intervals) {
    const order = intervals.map(([start, end]) => [start, end]).sort((a, b) => a[0] - b[0] || a[1] - b[1]);
    const n = order.length;
    const result = [];
    let largestEnd = -1;
    for (let i = 0; i < n; i++) {
        const [start, end] = order[i];
        // After the last interval nothing starts, so use a point just past its end.
        const nextStart = i + 1 < n ? order[i + 1][0] : end + 1;
        const hitsEarlier = largestEnd >= start;
        const hitsLater = nextStart <= end;
        if (!hitsEarlier && !hitsLater) result.push([start, end]);
        largestEnd = Math.max(largestEnd, end);
    }
    return result;
}
