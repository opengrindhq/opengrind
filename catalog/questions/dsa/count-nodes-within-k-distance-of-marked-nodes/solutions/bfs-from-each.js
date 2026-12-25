function countWithinK(n, edges, k, marked) {
    const adj = Array.from({length: n}, () => []);
    for (const [u, v] of edges) {
        adj[u].push(v);
        adj[v].push(u);
    }
    const distances = (source) => {
        const dist = new Array(n).fill(-1);
        dist[source] = 0;
        const queue = [source];
        for (let head = 0; head < queue.length; head++) {
            const node = queue[head];
            for (const nxt of adj[node]) {
                if (dist[nxt] < 0) {
                    dist[nxt] = dist[node] + 1;
                    queue.push(nxt);
                }
            }
        }
        return dist;
    };
    const worst = new Array(n).fill(0);
    for (const source of marked) {
        const dist = distances(source);
        for (let v = 0; v < n; v++) {
            worst[v] = Math.max(worst[v], dist[v]);
        }
    }
    let count = 0;
    for (let v = 0; v < n; v++) {
        if (worst[v] < k) count++;
    }
    return count;
}
