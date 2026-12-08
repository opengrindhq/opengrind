function canSplitEqual(adj, k) {
    const n = adj.length;
    if (n % k !== 0) return false;
    const need = n / k;
    const parent = new Array(n).fill(-1);
    const seen = new Array(n).fill(false);
    const order = [];
    const todo = [0];
    seen[0] = true;
    while (todo.length > 0) {
        const u = todo.pop();
        order.push(u);
        for (const v of adj[u]) {
            if (!seen[v]) {
                seen[v] = true;
                parent[v] = u;
                todo.push(v);
            }
        }
    }
    const size = new Array(n).fill(1);
    let cuts = 0;
    for (let i = n - 1; i >= 0; i--) {
        const u = order[i];
        if (u !== 0 && size[u] % need === 0) cuts++;
        if (parent[u] >= 0) size[parent[u]] += size[u];
    }
    return cuts === k - 1;
}
