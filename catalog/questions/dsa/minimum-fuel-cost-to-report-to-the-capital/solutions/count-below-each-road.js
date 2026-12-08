function minimumFuelCost(roads, seats) {
    const n = roads.length + 1;
    const adj = Array.from({ length: n }, () => []);
    for (const [a, b] of roads) {
        adj[a].push(b);
        adj[b].push(a);
    }
    // Breadth-first order from the capital: every city comes after its parent.
    const parent = new Array(n).fill(-1);
    const seen = new Array(n).fill(false);
    const order = [0];
    seen[0] = true;
    for (let i = 0; i < order.length; i++) {
        const v = order[i];
        for (const w of adj[v]) {
            if (!seen[w]) {
                seen[w] = true;
                parent[w] = v;
                order.push(w);
            }
        }
    }
    const below = new Array(n).fill(1);
    let fuel = 0;
    // Children are handled before their parents, so each count is complete when it is used.
    for (let i = n - 1; i >= 1; i--) {
        const v = order[i];
        fuel += Math.floor((below[v] + seats - 1) / seats);
        below[parent[v]] += below[v];
    }
    return fuel;
}
