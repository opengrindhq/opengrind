function maxResources(starts, ends, counts) {
    let best = 0;
    // The total only rises when an interval starts, so the start moments are enough.
    for (const t of starts) {
        let total = 0;
        for (let i = 0; i < starts.length; i++) {
            if (starts[i] <= t && t < ends[i]) {  // running at t; one that stops at t is already gone
                total += counts[i];
            }
        }
        best = Math.max(best, total);
    }
    return best;
}
