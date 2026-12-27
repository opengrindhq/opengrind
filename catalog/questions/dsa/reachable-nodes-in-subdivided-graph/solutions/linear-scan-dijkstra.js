function reachableNodes(edges, maxMoves, n) {
    const INF = Infinity;
    const adj = Array.from({ length: n }, () => []);
    for (const [u, v, cnt] of edges) {
        // Crossing an edge takes cnt + 1 steps through its chain.
        adj[u].push([v, cnt + 1]);
        adj[v].push([u, cnt + 1]);
    }
    const dist = new Array(n).fill(INF);
    dist[0] = 0;
    const done = new Array(n).fill(false);
    for (let round = 0; round < n; round++) {
        // Pick the closest node not yet settled by scanning them all.
        let node = -1;
        for (let i = 0; i < n; i++) {
            if (!done[i] && dist[i] < INF && (node === -1 || dist[i] < dist[node])) node = i;
        }
        if (node === -1) break;
        done[node] = true;
        for (const [nxt, steps] of adj[node]) {
            const arrival = dist[node] + steps;
            if (arrival < dist[nxt]) dist[nxt] = arrival;
        }
    }
    let reachable = dist.filter((d) => d <= maxMoves).length;
    for (const [u, v, cnt] of edges) {
        // Each end walks into the chain with the steps it has left, and there are only cnt new nodes.
        const leftU = Math.max(0, maxMoves - dist[u]);
        const leftV = Math.max(0, maxMoves - dist[v]);
        const fromU = Math.min(cnt, leftU);
        const fromV = Math.min(cnt, leftV);
        const added = Math.min(cnt, fromU + fromV);
        reachable += added;
    }
    return reachable;
}
