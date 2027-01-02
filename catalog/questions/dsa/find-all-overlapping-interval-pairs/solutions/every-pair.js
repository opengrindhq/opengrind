function findOverlappingPairs(intervals) {
    const n = intervals.length;
    const pairs = [];
    for (let i = 0; i < n; i++) {
        const [start, end] = intervals[i];
        for (let j = i + 1; j < n; j++) {
            if (intervals[j][0] < end && start < intervals[j][1]) pairs.push([i, j]);
        }
    }
    return pairs;
}
