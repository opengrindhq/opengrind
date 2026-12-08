function magnificentSets(n, edges) {
    const adj = Array.from({ length: n + 1 }, () => []);
    for (const [a, b] of edges) {
        adj[a].push(b);
        adj[b].push(a);
    }
    // For each piece (keyed by its smallest node), the most groups any one starting node can give.
    const best = new Array(n + 1).fill(0);
    for (let start = 1; start <= n; start++) {
        const dist = new Array(n + 1).fill(-1);
        const queue = [start];
        dist[start] = 0;
        let smallest = start;
        for (let i = 0; i < queue.length; i++) {
            const v = queue[i];
            smallest = Math.min(smallest, v);
            for (const w of adj[v]) {
                if (dist[w] === -1) {
                    dist[w] = dist[v] + 1;
                    queue.push(w);
                } else if (dist[w] === dist[v]) {
                    // An edge inside one ring closes an odd loop, so no split exists.
                    return -1;
                }
            }
        }
        best[smallest] = Math.max(best[smallest], dist[queue[queue.length - 1]] + 1);
    }
    return best.reduce((x, y) => x + y, 0);
}
