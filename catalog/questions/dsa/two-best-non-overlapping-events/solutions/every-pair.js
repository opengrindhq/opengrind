function maxTwoEvents(events) {
    const n = events.length;
    let best = 0;
    for (const e of events) best = Math.max(best, e[2]);
    for (let i = 0; i < n; i++) {
        const [, end, value] = events[i];
        for (let j = 0; j < n; j++) {
            if (i !== j && end < events[j][0]) {
                best = Math.max(best, value + events[j][2]);
            }
        }
    }
    return best;
}
