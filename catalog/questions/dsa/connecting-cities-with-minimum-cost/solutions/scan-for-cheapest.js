function minimumCost(n, edges) {
    const group = Array.from({ length: n + 1 }, (_, i) => i);
    let total = 0, joined = 0;
    while (joined < n - 1) {
        let best = null;
        for (const road of edges) {
            const [u, v, cost] = road;
            if (group[u] !== group[v] && (best === null || cost < best[2])) {
                best = road;
            }
        }
        if (best === null) return -1;
        const [u, v, cost] = best;
        const oldLabel = group[v], newLabel = group[u];
        for (let city = 1; city <= n; city++) {
            if (group[city] === oldLabel) group[city] = newLabel;
        }
        total += cost;
        joined++;
    }
    return total;
}
