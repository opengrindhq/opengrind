function findOverlappingPairs(intervals) {
    const order = intervals.map((_, i) => i);
    order.sort((a, b) => intervals[a][0] - intervals[b][0]);
    let active = [];
    const pairs = [];
    for (const j of order) {
        const start = intervals[j][0];
        const running = active.filter(k => intervals[k][1] > start);
        for (const k of running) pairs.push([Math.min(k, j), Math.max(k, j)]);
        active = running;
        active.push(j);
    }
    return pairs;
}
