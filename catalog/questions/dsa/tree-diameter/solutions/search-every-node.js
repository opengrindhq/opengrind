function treeDiameter(n, edges) {
    const adj = Array.from({ length: n }, () => []);
    for (const [a, b] of edges) {
        adj[a].push(b);
        adj[b].push(a);
    }
    let best = 0;
    for (let start = 0; start < n; start++) {
        const dist = new Array(n).fill(-1);
        dist[start] = 0;
        const queue = [start];
        let head = 0;
        let far = start;
        while (head < queue.length) {
            const node = queue[head++];
            far = node; // the queue gives the nearest first, so the last one out is a farthest node
            for (const nxt of adj[node]) {
                if (dist[nxt] < 0) {
                    dist[nxt] = dist[node] + 1;
                    queue.push(nxt);
                }
            }
        }
        const reach = dist[far];
        best = Math.max(best, reach);
    }
    return best;
}
