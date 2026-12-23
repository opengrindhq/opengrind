/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {number[]}
 */
function shortestDagDistances(n, edges) {
    // Relax every edge in the order given, and repeat until no distance changes.
    const dist = new Array(n).fill(-1);
    dist[0] = 0;
    let changed = true;
    while (changed) {
        changed = false;
        for (const [u, v, w] of edges) {
            if (dist[u] !== -1 && (dist[v] === -1 || dist[u] + w < dist[v])) {
                dist[v] = dist[u] + w;
                changed = true;
            }
        }
    }
    return dist;
}
