function timeTaken(edges) {
    const n = edges.length + 1;
    const adj = Array.from({ length: n }, () => []);
    for (const [u, v] of edges) {
        adj[u].push(v);
        adj[v].push(u);
    }
    const cost = Array.from({ length: n }, (_, v) => (v % 2 === 1 ? 1 : 2));
    const parent = new Array(n).fill(-1);
    const seen = new Array(n).fill(false);
    const order = [];
    const todo = [0];
    seen[0] = true;
    while (todo.length) {
        const v = todo.pop();
        order.push(v);
        for (const w of adj[v]) {
            if (!seen[w]) {
                seen[w] = true;
                parent[w] = v;
                todo.push(w);
            }
        }
    }
    const down = new Array(n).fill(0), up = new Array(n).fill(0);
    for (let idx = n - 1; idx >= 0; idx--) {
        const v = order[idx], p = parent[v];
        if (p >= 0) down[p] = Math.max(down[p], cost[v] + down[v]);
    }
    for (const v of order) {
        let best = 0, second = 0, bestChild = -1;
        for (const c of adj[v]) {
            if (c === parent[v]) continue;
            const val = cost[c] + down[c];
            if (val > best) {
                second = best;
                best = val;
                bestChild = c;
            } else if (val > second) {
                second = val;
            }
        }
        for (const c of adj[v]) {
            if (c === parent[v]) continue;
            const other = c === bestChild ? second : best;
            up[c] = cost[v] + Math.max(up[v], other);
        }
    }
    return Array.from({ length: n }, (_, v) => Math.max(down[v], up[v]));
}
