// The shortest road between each pair, both ways: 0 to itself, INF where no road joins them.
function roadTable(n, roads, INF) {
    const base = Array.from({ length: n }, () => new Array(n).fill(INF));
    for (let i = 0; i < n; i++) base[i][i] = 0;
    for (const [u, v, w] of roads) {
        if (w < base[u][v]) {
            base[u][v] = w;
            base[v][u] = w;
        }
    }
    return base;
}

/**
 * @param {number} n
 * @param {number} maxDistance
 * @param {number[][]} roads
 * @return {number}
 */
function numberOfSets(n, maxDistance, roads) {
    const INF = Infinity;
    const base = roadTable(n, roads, INF);
    let count = 0;
    for (let keep = 0; keep < (1 << n); keep++) {
        // Bit i of keep is set when branch i stays open.
        const nodes = [];
        for (let i = 0; i < n; i++) if ((keep >> i) & 1) nodes.push(i);
        const dist = base.map((row) => row.slice());
        // Let each open branch in turn be a stop, and keep any shorter way it gives.
        for (const k of nodes) {
            for (const i of nodes) {
                for (const j of nodes) {
                    if (dist[i][k] + dist[k][j] < dist[i][j]) {
                        const through = dist[i][k] + dist[k][j];
                        dist[i][j] = through;
                    }
                }
            }
        }
        let farthest = 0;
        for (const i of nodes) for (const j of nodes) farthest = Math.max(farthest, dist[i][j]);
        if (farthest <= maxDistance) count++;
    }
    return count;
}
