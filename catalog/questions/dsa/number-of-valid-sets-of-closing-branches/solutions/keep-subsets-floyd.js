/**
 * @param {number} n
 * @param {number} maxDistance
 * @param {number[][]} roads
 * @return {number}
 */
function numberOfSets(n, maxDistance, roads) {
    const INF = Infinity;
    const base = Array.from({ length: n }, () => new Array(n).fill(INF));
    for (let i = 0; i < n; i++) base[i][i] = 0;
    for (const [u, v, w] of roads) {
        if (w < base[u][v]) {
            base[u][v] = w;
            base[v][u] = w;
        }
    }
    let count = 0;
    for (let keep = 0; keep < (1 << n); keep++) {
        const nodes = [];
        for (let i = 0; i < n; i++) if ((keep >> i) & 1) nodes.push(i);
        const dist = base.map((row) => row.slice());
        for (const k of nodes) {
            for (const i of nodes) {
                for (const j of nodes) {
                    if (dist[i][k] + dist[k][j] < dist[i][j]) dist[i][j] = dist[i][k] + dist[k][j];
                }
            }
        }
        let ok = true;
        for (const i of nodes) for (const j of nodes) if (dist[i][j] > maxDistance) ok = false;
        if (ok) count++;
    }
    return count;
}
