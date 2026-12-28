function triangleDistances(n, edges) {
    const adj = Array.from({length: n}, () => []);
    const deg = new Array(n).fill(0);
    for (const [u, v] of edges) {
        adj[u].push(v);
        adj[v].push(u);
        deg[u]++;
        deg[v]++;
    }
    // A leaf has one neighbour, so it can't be on the triangle. Removing it may make a new leaf.
    const removed = new Array(n).fill(false);
    const leaves = [];
    for (let i = 0; i < n; i++) if (deg[i] === 1) leaves.push(i);
    while (leaves.length) {
        const leaf = leaves.pop();
        removed[leaf] = true;
        const stillHere = adj[leaf].filter((w) => !removed[w]);  // one node at most
        for (const neighbour of stillHere) {
            deg[neighbour]--;
            if (deg[neighbour] === 1) leaves.push(neighbour);
        }
    }
    // A node that never had an edge is still here too, so ask for two neighbours.
    const triangle = [];
    for (let i = 0; i < n; i++) if (!removed[i] && deg[i] >= 2) triangle.push(i);
    const dist = new Array(n).fill(-1);
    for (const i of triangle) dist[i] = 0;
    const queue = [...triangle];
    for (let head = 0; head < queue.length; head++) {
        const node = queue[head];
        for (const near of adj[node]) {
            if (dist[near] === -1) {
                dist[near] = dist[node] + 1;
                queue.push(near);
            }
        }
    }
    return dist;
}
