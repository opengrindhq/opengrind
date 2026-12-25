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
    const d0 = distances(marked[0]);
    let a = marked[0];
    for (const m of marked) {
        if (d0[m] > d0[a]) a = m;
    }
    const da = distances(a);
    let b = a;
    for (const m of marked) {
        if (da[m] > da[b]) b = m;
    }
    const db = distances(b);
    let count = 0;
    for (let v = 0; v < n; v++) {
        const worst = Math.max(da[v], db[v]); // how far v's farthest marked node is
        if (worst < k) count++;
    }
    return count;
}
