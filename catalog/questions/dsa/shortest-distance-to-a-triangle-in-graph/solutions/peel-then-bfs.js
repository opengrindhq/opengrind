function triangleDistances(n, edges) {
    const adj = Array.from({length: n}, () => []);
    const deg = new Array(n).fill(0);
    for (const [u, v] of edges) {
        adj[u].push(v);
        adj[v].push(u);
        deg[u]++;
        deg[v]++;
    }
    const removed = new Array(n).fill(false);
    const leaves = [];
    for (let i = 0; i < n; i++) if (deg[i] === 1) leaves.push(i);
    while (leaves.length) {
        const u = leaves.pop();
        removed[u] = true;
        for (const w of adj[u]) {
            if (!removed[w]) {
                deg[w]--;
                if (deg[w] === 1) leaves.push(w);
            }
        }
    }
    const dist = new Array(n).fill(-1);
    const queue = [];
    for (let i = 0; i < n; i++) {
        if (!removed[i] && deg[i] >= 2) {
            dist[i] = 0;
            queue.push(i);
        }
    }
    for (let h = 0; h < queue.length; h++) {
        const u = queue[h];
        for (const w of adj[u]) {
            if (dist[w] === -1) {
                dist[w] = dist[u] + 1;
                queue.push(w);
            }
        }
    }
    return dist;
}
