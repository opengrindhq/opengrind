function maxResources(starts, ends, counts) {
    const events = [];
    for (let i = 0; i < starts.length; i++) {
        events.push([starts[i], 1, counts[i]]);
        events.push([ends[i], 0, -counts[i]]);
    }
    events.sort((a, b) => a[0] - b[0] || a[1] - b[1] || a[2] - b[2]);
    let current = 0, best = 0;
    for (const e of events) {
        current += e[2];
        best = Math.max(best, current);
    }
    return best;
}
