function applyRangeUpdates(length, updates) {
    const arr = new Array(length).fill(0);
    for (const [start, end, inc] of updates) {
        for (let i = start; i <= end; i++) {
            arr[i] += inc;
        }
    }
    return arr;
}
