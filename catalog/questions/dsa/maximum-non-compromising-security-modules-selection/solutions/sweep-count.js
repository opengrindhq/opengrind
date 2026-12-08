function maxSelectedModules(capacities, thresholds) {
    const events = [];
    for (const e of thresholds) events.push([e, 1]);
    for (const s of capacities) events.push([s, -1]);
    events.sort((a, b) => a[0] - b[0] || a[1] - b[1]);
    let open = 0, best = 0;
    for (const [, delta] of events) {
        open += delta;
        best = Math.max(best, open);
    }
    return best;
}
