/**
 * @param {number} vertexCount
 * @param {number[][]} edges
 * @param {number} source
 * @return {number[]}
 */
function shortestDistances(vertexCount, edges, source) {
    const INF = 1000000000;
    const onePass = (cost) => {
        let changed = false;
        for (const [u, v, w] of edges) {
            if (cost[u] !== INF && cost[u] + w < cost[v]) {
                cost[v] = cost[u] + w;
                changed = true;
            }
        }
        return changed;
    };
    // Starting every city at 0 is like a free route into each one. If costs still fall in
    // pass number vertexCount, some loop of routes is negative.
    const probe = new Array(vertexCount).fill(0);
    let negativeLoop = true;
    for (let i = 0; i < vertexCount; i++) {
        if (!onePass(probe)) {
            negativeLoop = false;
            break;
        }
    }
    if (negativeLoop) return [-1];

    const dist = new Array(vertexCount).fill(INF);
    dist[source] = 0;
    for (let i = 0; i < vertexCount - 1; i++) {
        if (!onePass(dist)) break;
    }
    return dist;
}
