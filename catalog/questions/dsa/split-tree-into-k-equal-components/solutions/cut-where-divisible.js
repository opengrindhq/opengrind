function canSplitEqual(adj, k) {
    const n = adj.length;
    if (n % k !== 0) return false;
    const need = n / k;
    const parent = new Array(n).fill(-1);
    const seen = new Array(n).fill(false);
    const order = [];
    const todo = [0];
    seen[0] = true;
    // Walk outward from node 0, so every node is listed after its parent.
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
    // Read backwards, every node comes after all the nodes below it.
    for (let i = n - 1; i >= 0; i--) {
        const u = order[i];
        const p = parent[u];
        const below = size[u]; // complete: u and everything under it
        const rest = below % need;
        if (u !== 0 && rest === 0) cuts++;
        if (p >= 0) size[p] += below;
    }
    return cuts === k - 1;
}
