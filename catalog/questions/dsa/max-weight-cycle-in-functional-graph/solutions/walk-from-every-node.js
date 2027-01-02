function maxCycleWeight(target, weight) {
    const n = target.length;
    let best = -Infinity;
    for (let start = 0; start < n; start++) {
        let total = 0;
        let node = start;
        // A cycle has at most n edges, so n steps are enough to come back.
        for (let steps = 1; steps <= n; steps++) {
            total += weight[node];
            node = target[node];
            if (node === start) {
                best = Math.max(best, total);
                break;
            }
        }
    }
    return best;
}
