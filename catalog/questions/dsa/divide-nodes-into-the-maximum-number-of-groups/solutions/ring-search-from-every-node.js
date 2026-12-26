function magnificentSets(n, edges) {
    const adj = Array.from({ length: n + 1 }, () => []);
    for (const [a, b] of edges) {
        adj[a].push(b);
        adj[b].push(a);
    }
    // For each piece (named by its smallest node), the most groups any one start gives.
    const best = new Array(n + 1).fill(0);
    for (let start = 1; start <= n; start++) {
        const dist = new Array(n + 1).fill(-1);
        const queue = [start];
        dist[start] = 0;
        let piece = start;
        for (let i = 0; i < queue.length; i++) {
            const v = queue[i];
            piece = Math.min(piece, v);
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
        const groups = dist[queue[queue.length - 1]] + 1;
        best[piece] = Math.max(best[piece], groups);
    }
    return best.reduce((x, y) => x + y, 0);
}
