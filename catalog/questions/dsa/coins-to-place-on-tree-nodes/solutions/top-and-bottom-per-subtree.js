function placedCoins(edges, cost) {
    const n = cost.length;
    const adj = Array.from({ length: n }, () => []);
    for (const [a, b] of edges) {
        adj[a].push(b);
        adj[b].push(a);
    }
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
    const size = new Array(n).fill(1);
    const top = new Array(n);
    const low = new Array(n);
    for (let i = n - 1; i >= 0; i--) {
        const v = order[i];
        const pool = new Set([v]);
        for (const w of adj[v]) {
            if (w !== parent[v]) {
                size[v] += size[w];
                for (const x of top[w]) pool.add(x);
                for (const x of low[w]) pool.add(x);
            }
        }
        const ranked = [...pool].sort((a, b) => cost[a] - cost[b]);
        low[v] = ranked.slice(0, 2);
        top[v] = ranked.slice(-3);
    }
    const coins = [];
    for (let v = 0; v < n; v++) {
        if (size[v] < 3) {
            coins.push(1);
            continue;
        }
        const hi = top[v];
        const lo = low[v];
        const [third, second, largest] = hi.map((x) => cost[x]);
        const [smallest, nextSmallest] = lo.map((x) => cost[x]);
        const productTop = largest * second * third;
        const productMixed = largest * smallest * nextSmallest;
        coins.push(Math.max(0, productTop, productMixed));
    }
    return coins;
}
