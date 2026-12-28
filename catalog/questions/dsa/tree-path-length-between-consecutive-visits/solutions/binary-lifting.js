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

    // up[j][v] is the node 2^j steps above v. A jump that would pass the root stays on it.
    let levels = 1;
    while ((1 << levels) < n) levels++;
    const up = [parent];
    for (let j = 1; j < levels; j++) {
        const prev = up[j - 1];
        const row = new Array(n).fill(0);
        for (let v = 0; v < n; v++) {
            const mid = prev[v];  // halfway there
            row[v] = prev[mid];
        }
        up.push(row);
    }

    const lca = (x, y) => {
        if (depth[x] < depth[y]) [x, y] = [y, x];
        // Lift the deeper node by the gap between the depths, one binary digit at a time.
        const gap = depth[x] - depth[y];
        for (let k = 0, rest = gap; rest > 0; k++, rest >>= 1) {
            const digit = rest & 1;
            if (digit) x = up[k][x];
        }
        if (x === y) return x;
        // Climb together, longest jump first, but never onto a shared node.
        for (let size = levels - 1; size >= 0; size--) {
            const upX = up[size][x], upY = up[size][y];
            if (upX !== upY) {
                x = upX;
                y = upY;
            }
        }
        const above = up[0][x];  // both now stand right under it
        return above;
    };

    let total = 0;
    let cur = 0;
    for (const b of battles) {
        const meet = lca(cur, b);
        const leg = depth[cur] + depth[b] - 2 * depth[meet];
        total += leg;
        cur = b;
    }
    return total;
}
