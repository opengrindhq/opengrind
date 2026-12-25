function minCostToSupplyWater(wells, pipes) {
    const n = wells.length;
    // Node 0 is an imaginary source. A well at a house is a line from the source to it.
    const options = wells.map((cost, i) => [0, i + 1, cost]).concat(pipes);
    const group = Array.from({ length: n + 1 }, (_, node) => node);
    let total = 0;
    for (let round = 0; round < n; round++) {
        let best = null;
        for (const option of options) {
            const [a, b, cost] = option;
            if (group[a] !== group[b] && (best === null || cost < best[2])) {
                best = option;
            }
        }
        const [a, b, cost] = best;
        const oldLabel = group[b], newLabel = group[a];
        for (let node = 0; node <= n; node++) {
            if (group[node] === oldLabel) group[node] = newLabel;
        }
        total += cost;
    }
    return total;
}
