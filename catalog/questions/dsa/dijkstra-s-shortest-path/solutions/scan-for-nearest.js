/**
 * @param {number} vertexCount
 * @param {number[][]} edges
 * @param {number} source
 * @return {number[]}
 */
function shortestDistances(vertexCount, edges, source) {
    const INF = 1000000000;
    const graph = Array.from({length: vertexCount}, () => []);
    for (const [u, v, w] of edges) {
        graph[u].push([v, w]);
        graph[v].push([u, w]);
    }
    const dist = new Array(vertexCount).fill(INF);
    dist[source] = 0;
    const done = new Array(vertexCount).fill(false);
    for (let round = 0; round < vertexCount; round++) {
        // Pick the nearest town not yet finished. Scanning every town each step is the slow part.
        let u = -1;
        for (let x = 0; x < vertexCount; x++) {
            if (!done[x] && dist[x] < INF && (u === -1 || dist[x] < dist[u])) u = x;
        }
        if (u === -1) break;
        done[u] = true;
        for (const [v, w] of graph[u]) {
            const arrival = dist[u] + w;
            if (arrival < dist[v]) dist[v] = arrival;
        }
    }
    return dist;
}
