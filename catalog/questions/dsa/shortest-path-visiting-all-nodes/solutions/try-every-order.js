function shortestPathLength(graph) {
    const n = graph.length;
    // Shortest distance between every pair of nodes, found by Floyd-Warshall.
    const dist = Array.from({ length: n }, () => new Array(n).fill(Infinity));
    for (let i = 0; i < n; i++) {
        dist[i][i] = 0;
        for (const j of graph[i]) dist[i][j] = 1;
    }
    for (let k = 0; k < n; k++)
        for (let i = 0; i < n; i++)
            for (let j = 0; j < n; j++)
                dist[i][j] = Math.min(dist[i][j], dist[i][k] + dist[k][j]);
    // Try every order of first visits; the walk between consecutive nodes follows shortest paths.
    const order = new Array(n).fill(0);
    const used = new Array(n).fill(false);
    let best = Infinity;

    // Fill place `at` of the order with each node not yet used. `total` is the length of the legs so far.
    function place(at, total) {
        if (at === n) {
            best = Math.min(best, total);
            return;
        }
        for (let node = 0; node < n; node++) {
            if (used[node]) continue;
            used[node] = true;
            order[at] = node;
            place(at + 1, at === 0 ? 0 : total + dist[order[at - 1]][node]);
            used[node] = false;
        }
    }

    place(0, 0);
    return best;
}
