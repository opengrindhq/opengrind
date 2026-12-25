/**
 * @param {number} vertices
 * @param {number[][]} edges
 * @param {number} source
 * @return {number}
 */
function longestPath(vertices, edges, source) {
    const adj = Array.from({length: vertices}, () => []);
    const indegree = new Array(vertices).fill(0);
    for (const [x, y] of edges) {
        adj[x].push(y);
        indegree[y]++;
    }
    const queue = [];
    for (let v = 0; v < vertices; v++) if (indegree[v] === 0) queue.push(v);
    const order = [];
    for (let head = 0; head < queue.length; head++) {
        const v = queue[head];
        order.push(v);
        for (const w of adj[v]) {
            indegree[w]--;
            if (indegree[w] === 0) queue.push(w);
        }
    }
    const dist = new Array(vertices).fill(-1);
    dist[source] = 0;
    for (const v of order) {
        if (dist[v] < 0) continue;
        for (const w of adj[v]) {
            const candidate = dist[v] + 1;
            dist[w] = Math.max(dist[w], candidate);
        }
    }
    return Math.max(...dist);
}
