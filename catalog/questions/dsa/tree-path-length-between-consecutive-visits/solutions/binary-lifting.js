function totalTravel(n, edges, battles) {
    const adj = Array.from({length: n}, () => []);
    for (const [u, v] of edges) {
        adj[u].push(v);
        adj[v].push(u);
    }
    const parent = new Array(n).fill(0);
    const depth = new Array(n).fill(0);
    const seen = new Array(n).fill(false);
    seen[0] = true;
    const order = [0];
    for (let i = 0; i < order.length; i++) {
        const x = order[i];
        for (const y of adj[x]) {
            if (!seen[y]) {
                seen[y] = true;
                parent[y] = x;
                depth[y] = depth[x] + 1;
                order.push(y);
            }
        }
    }
    let levels = 1;
    while ((1 << levels) < n) levels++;
    const up = [parent];
    for (let k = 1; k < levels; k++) {
        const prev = up[k - 1];
        up.push(prev.map((_, v) => prev[prev[v]]));
    }
    let total = 0, cur = 0;
    for (const b of battles) {
        let a = cur, d = b;
        if (depth[a] < depth[d]) {
            const t = a;
            a = d;
            d = t;
        }
        let diff = depth[a] - depth[d];
        for (let k = 0; diff > 0; k++, diff >>= 1) {
            if (diff & 1) a = up[k][a];
        }
        if (a !== d) {
            for (let k = levels - 1; k >= 0; k--) {
                if (up[k][a] !== up[k][d]) {
                    a = up[k][a];
                    d = up[k][d];
                }
            }
            a = up[0][a];
        }
        total += depth[cur] + depth[b] - 2 * depth[a];
        cur = b;
    }
    return total;
}
