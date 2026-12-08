function shortestDistances(vertices, edges, queries) {
    const INF = 1e18;
    const n = vertices;
    const dist = Array.from({length: n + 1}, () => new Array(n + 1).fill(INF));
    for (let i = 1; i <= n; i++) dist[i][i] = 0;
    for (const [u, v, w] of edges) {
        if (w < dist[u][v]) {
            dist[u][v] = w;
            dist[v][u] = w;
        }
    }
    for (let k = 1; k <= n; k++)
        for (let i = 1; i <= n; i++)
            for (let j = 1; j <= n; j++)
                if (dist[i][k] + dist[k][j] < dist[i][j])
                    dist[i][j] = dist[i][k] + dist[k][j];
    return queries.map(([u, v]) => (dist[u][v] < INF ? dist[u][v] : -1));
}
