function maxKDivisibleComponents(n, edges, values, k) {
    const m = edges.length;
    let best = 0;
    const find = (group, x) => {
        while (group[x] !== x) x = group[x];
        return x;
    };
    // Try every set of edges to cut. Bit i of `cut` says whether edge i is removed.
    for (let cut = 0; cut < 2 ** m; cut++) {
        // Join the two ends of every edge that stays.
        const group = Array.from({ length: n }, (_, v) => v);
        for (let i = 0; i < m; i++) {
            const removed = Math.floor(cut / 2 ** i) % 2 === 1;
            if (!removed) group[find(group, edges[i][0])] = find(group, edges[i][1]);
        }
        const totals = new Array(n).fill(0);
        for (let v = 0; v < n; v++) totals[find(group, v)] += values[v];
        let pieces = 0;
        let good = true;
        for (let v = 0; v < n; v++) {
            if (group[v] === v) {
                pieces++;
                if (totals[v] % k !== 0) good = false;
            }
        }
        if (good) best = Math.max(best, pieces);
    }
    return best;
}
