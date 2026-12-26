function earliestArrival(n, edges, periods, src, des) {
    const inf = 2 ** 62;
    const best = new Array(n).fill(inf);
    best[src] = 0;
    let changed = true;
    while (changed) {
        changed = false;
        for (const [u, v, w] of edges) {
            for (const [a, b] of [[u, v], [v, u]]) {
                if (best[a] === inf) continue;
                const p = periods[a];
                const leave = Math.ceil(best[a] / p) * p;
                const arrive = leave + w;
                if (arrive < best[b]) {
                    best[b] = arrive;
                    changed = true;
                }
            }
        }
    }
    return best[des] < inf ? best[des] : -1;
}
