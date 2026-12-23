/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {number[]}
 */
function shortestDistances(n, edges) {
    const INF = Infinity;
    const dist = new Array(n).fill(INF);
    dist[0] = 0;
    let changed = true;
    while (changed) {
        changed = false;
        for (const [u, v] of edges) {
            if (dist[u] + 1 < dist[v]) {
                dist[v] = dist[u] + 1;
                changed = true;
            }
            if (dist[v] + 1 < dist[u]) {
                dist[u] = dist[v] + 1;
                changed = true;
            }
        }
    }
    return dist.map((d) => (d === INF ? -1 : d));
}
