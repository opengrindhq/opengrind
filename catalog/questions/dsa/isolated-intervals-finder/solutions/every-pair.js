function findIsolated(intervals) {
    const n = intervals.length;
    const result = [];
    for (let i = 0; i < n; i++) {
        const [start, end] = intervals[i];
        let clear = true;
        for (let j = 0; j < n; j++) {
            const [otherStart, otherEnd] = intervals[j];
            if (i !== j && start <= otherEnd && otherStart <= end) {
                clear = false;
                break;
            }
        }
        if (clear) result.push([start, end]);
    }
    return result.sort((a, b) => a[0] - b[0]);
}
