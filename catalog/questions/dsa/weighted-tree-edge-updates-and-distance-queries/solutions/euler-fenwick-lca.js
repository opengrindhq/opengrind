function weightedTreeQuerySum(n, edges, queries) {
    const adj = Array.from({ length: n }, () => []);
    for (const [u, v, w] of edges) {
        adj[u].push([v, w]);
        adj[v].push([u, w]);
    }
    const parent = new Array(n).fill(-1);
    const weight = new Array(n).fill(0);
    const depth = new Array(n).fill(0);
    const tin = new Array(n).fill(0);
    const size = new Array(n).fill(1);
    const order = [];
    const seen = new Array(n).fill(false);
    seen[0] = true;
    const pending = [0];
    while (pending.length > 0) {
        const u = pending.pop();
        tin[u] = order.length;
        order.push(u);
        for (const [v, w] of adj[u]) {
            if (!seen[v]) {
                seen[v] = true;
                parent[v] = u;
                weight[v] = w;
                depth[v] = depth[u] + 1;
                pending.push(v);
            }
        }
    }
    for (let i = n - 1; i >= 0; i--) {
        const u = order[i];
        if (parent[u] >= 0) size[parent[u]] += size[u];
    }
    const tout = tin.map((t, u) => t + size[u] - 1);
    let LOG = 1;
    while ((1 << LOG) <= n) LOG++;
    const up = [parent.map((p) => (p < 0 ? 0 : p))];
    for (let k = 1; k < LOG; k++) {
        const prev = up[k - 1];
        up.push(prev.map((_, v) => prev[prev[v]]));
    }
    const bit = new Array(n + 1).fill(0);
    const add = (i, delta) => {
        for (i++; i <= n; i += i & -i) bit[i] += delta;
    };
    const rangeAdd = (l, r, delta) => {
        add(l, delta);
        add(r + 1, -delta);
    };
    const point = (i) => {
        let s = 0;
        for (i++; i > 0; i -= i & -i) s += bit[i];
        return s;
    };
    const lca = (a, b) => {
        if (depth[a] < depth[b]) [a, b] = [b, a];
        let diff = depth[a] - depth[b];
        for (let k = 0; diff > 0; k++, diff >>= 1) {
            if (diff & 1) a = up[k][a];
        }
        if (a === b) return a;
        for (let k = LOG - 1; k >= 0; k--) {
            if (up[k][a] !== up[k][b]) {
                a = up[k][a];
                b = up[k][b];
            }
        }
        return up[0][a];
    };
    for (let c = 0; c < n; c++) rangeAdd(tin[c], tout[c], weight[c]);
    let total = 0;
    for (const [kind, x, y, w] of queries) {
        if (kind === 1) {
            const c = parent[x] === y ? x : y;
            rangeAdd(tin[c], tout[c], w - weight[c]);
            weight[c] = w;
        } else {
            const top = lca(x, y);
            total += point(tin[x]) + point(tin[y]) - 2 * point(tin[top]);
        }
    }
    return total;
}
