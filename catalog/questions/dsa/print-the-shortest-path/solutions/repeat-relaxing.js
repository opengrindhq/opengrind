function shortestRoute(n, edges) {
    const cameFrom = new Array(n + 1).fill(0);
    const best = new Array(n + 1).fill(Infinity);
    best[1] = 0;
    for (let pass = 0; pass < n - 1; pass++) {
        for (const [a, b, w] of edges) {
            for (const [u, v] of [[a, b], [b, a]]) {
                if (best[u] + w < best[v]) {
                    cameFrom[v] = u;
                    best[v] = best[u] + w;
                }
            }
        }
    }
    if (best[n] === Infinity) return [-1];
    const route = [];
    for (let t = n; t !== 1; t = cameFrom[t]) route.push(t);
    route.push(1);
    route.reverse();
    return [best[n], ...route];
}
