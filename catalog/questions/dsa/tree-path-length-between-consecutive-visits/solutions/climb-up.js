function totalTravel(n, edges, battles) {
    const adj = Array.from({length: n}, () => []);
    for (const [u, v] of edges) {
        adj[u].push(v);
        adj[v].push(u);
    }

    // Walk out from the root once, noting each node's parent and depth.
    const parent = new Array(n).fill(0);
    const depth = new Array(n).fill(0);
    const seen = new Array(n).fill(false);
    seen[0] = true;
    const order = [0];
    for (let i = 0; i < order.length; i++) {
        const node = order[i];
        for (const near of adj[node]) {
            if (!seen[near]) {
                seen[near] = true;
                parent[near] = node;
                depth[near] = depth[node] + 1;
                order.push(near);
            }
        }
    }

    let total = 0;
    let cur = 0;
    for (const b of battles) {
        let x = cur, y = b;
        let leg = 0;
        while (depth[x] > depth[y]) {
            x = parent[x];
            leg++;
        }
        while (depth[y] > depth[x]) {
            y = parent[y];
            leg++;
        }
        while (x !== y) {
            x = parent[x];
            y = parent[y];
            leg += 2;
        }
        total += leg;
        cur = b;
    }
    return total;
}
