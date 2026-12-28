function timeTaken(edges) {
    const n = edges.length + 1;
    const adj = Array.from({ length: n }, () => []);
    for (const [a, b] of edges) {
        adj[a].push(b);
        adj[b].push(a);
    }
    const cost = Array.from({ length: n }, (_, v) => (v % 2 === 1 ? 1 : 2));
    const parent = new Array(n).fill(-1);
    const seen = new Array(n).fill(false);
    const order = [];
    const todo = [0];
    seen[0] = true;
    while (todo.length) {
        const x = todo.pop();
        order.push(x);
        for (const y of adj[x]) {
            if (!seen[y]) {
                seen[y] = true;
                parent[y] = x;
                todo.push(y);
            }
        }
    }
    const down = new Array(n).fill(0), up = new Array(n).fill(0);
    for (let idx = n - 1; idx >= 0; idx--) {
        const v = order[idx], p = parent[v];
        if (p >= 0) {
            const through = cost[v] + down[v];
            down[p] = Math.max(down[p], through);
        }
    }
    for (const u of order) {
        let best = 0, second = 0, bestChild = -1;
        for (const c of adj[u]) {
            if (c === parent[u]) continue;
            const through = cost[c] + down[c];
            if (through > best) {
                second = best;
                best = through;
                bestChild = c;
            } else if (through > second) {
                second = through;
            }
        }
        for (const c of adj[u]) {
            if (c === parent[u]) continue;
            const other = c === bestChild ? second : best;
            const longer = Math.max(up[u], other);
            up[c] = cost[u] + longer;
        }
    }
    const times = new Array(n).fill(0);
    for (let v = 0; v < n; v++) times[v] = Math.max(down[v], up[v]);
    return times;
}
