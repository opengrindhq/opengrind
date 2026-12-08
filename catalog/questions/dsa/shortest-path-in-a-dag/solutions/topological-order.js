/**
 * @param {number} n
 * @param {number[][]} edges
 * @return {number[]}
 */
function shortestDagDistances(n, edges) {
    const adj = Array.from({ length: n }, () => []);
    const indegree = new Array(n).fill(0);
    for (const [u, v, w] of edges) {
        adj[u].push([v, w]);
        indegree[v]++;
    }

    const order = [];
    const ready = [];
    for (let v = 0; v < n; v++) {
        if (indegree[v] === 0) ready.push(v);
    }
    for (let head = 0; head < ready.length; head++) {
        const v = ready[head];
        order.push(v);
        for (const [to] of adj[v]) {
            if (--indegree[to] === 0) ready.push(to);
        }
    }

    const dist = new Array(n).fill(-1);
    dist[0] = 0;
    for (const v of order) {
        if (dist[v] === -1) continue;
        for (const [to, w] of adj[v]) {
            const candidate = dist[v] + w;
            if (dist[to] === -1 || candidate < dist[to]) dist[to] = candidate;
        }
    }
    return dist;
}
