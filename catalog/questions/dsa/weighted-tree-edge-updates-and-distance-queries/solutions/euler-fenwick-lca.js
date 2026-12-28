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
    const pending = [0];
    while (pending.length > 0) {
        const u = pending.pop();
        tin[u] = order.length;
        order.push(u);
        for (const [v, w] of adj[u]) {
            if (v !== parent[u]) {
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
    const point = (i) => {
        let s = 0;
        for (i++; i > 0; i -= i & -i) s += bit[i];
        return s;
    };
    const lca = (a, b) => {
        if (depth[a] < depth[b]) [a, b] = [b, a];
        let diff = depth[a] - depth[b];
        for (let k = 0; diff > 0; k++, diff >>= 1) {
            const digit = diff & 1;
            if (digit) a = up[k][a];
        }
        if (a === b) return a;
        for (let j = LOG - 1; j >= 0; j--) {
            if (up[j][a] !== up[j][b]) {
                a = up[j][a];
                b = up[j][b];
            }
        }
        return up[0][a];
    };
    for (let c = 0; c < n; c++) {
        add(tin[c], weight[c]);
        add(tout[c] + 1, -weight[c]);
    }
    let total = 0;
    for (const [kind, x, y, w] of queries) {
        if (kind === 1) {
            const child = parent[x] === y ? x : y;
            const change = w - weight[child];
            weight[child] = w;
            add(tin[child], change);
            add(tout[child] + 1, -change);
        } else {
            const meet = lca(x, y);
            const toX = point(tin[x]);
            const toY = point(tin[y]);
            const toMeet = point(tin[meet]);
            const answer = toX + toY - 2 * toMeet;
            total += answer;
        }
    }
    return total;
}
