function minReversals(n, edges, start, target) {
    const forward = Array.from({length: n}, () => []);
    const backward = Array.from({length: n}, () => []);
    for (const [u, v] of edges) {
        forward[u].push(v);
        backward[v].push(u);
    }
    const dist = new Array(n).fill(Infinity);
    dist[start] = 0;
    const dq = [start];
    while (dq.length > 0) {
        const u = dq.shift();
        for (const v of forward[u]) {
            if (dist[u] < dist[v]) {
                dist[v] = dist[u];
                dq.unshift(v);
            }
        }
        for (const w of backward[u]) {
            if (dist[u] + 1 < dist[w]) {
                dist[w] = dist[u] + 1;
                dq.push(w);
            }
        }
    }
    return dist[target] === Infinity ? -1 : dist[target];
}
