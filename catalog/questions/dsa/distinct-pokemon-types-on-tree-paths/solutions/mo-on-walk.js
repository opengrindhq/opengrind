function countDistinctTypes(n, roads, types, queries) {
    const adj = Array.from({length: n}, () => []);
    for (const [x, y] of roads) {
        adj[x].push(y);
        adj[y].push(x);
    }
    const parent = new Array(n).fill(0), depth = new Array(n).fill(0);
    const tin = new Array(n).fill(0), tout = new Array(n).fill(0), it = new Array(n).fill(0);
    const seen = new Array(n).fill(false);
    const walk = [0], st = [0];
    seen[0] = true;
    while (st.length > 0) {
        const v = st[st.length - 1];
        if (it[v] < adj[v].length) {
            const w = adj[v][it[v]++];
            if (!seen[w]) {
                seen[w] = true;
                parent[w] = v;
                depth[w] = depth[v] + 1;
                tin[w] = walk.length;
                walk.push(w);
                st.push(w);
            }
        } else {
            st.pop();
            tout[v] = walk.length;
            walk.push(v);
        }
    }
    let LOG = 1;
    while ((1 << LOG) <= n) LOG++;
    const up = [parent];
    for (let k = 1; k < LOG; k++) {
        const prev = up[k - 1];
        up.push(prev.map((_, v) => prev[prev[v]]));
    }
    const lca = (a, b) => {
        if (depth[a] < depth[b]) [a, b] = [b, a];
        let diff = depth[a] - depth[b];
        for (let k = 0; diff > 0; k++, diff >>= 1) if (diff & 1) a = up[k][a];
        if (a === b) return a;
        for (let k = LOG - 1; k >= 0; k--) {
            if (up[k][a] !== up[k][b]) { a = up[k][a]; b = up[k][b]; }
        }
        return up[0][a];
    };
    const ids = new Map(), col = new Array(n);
    for (let i = 0; i < n; i++) {
        if (!ids.has(types[i])) ids.set(types[i], ids.size);
        col[i] = ids.get(types[i]);
    }
    const m = queries.length;
    const ql = new Array(m), qr = new Array(m), qe = new Array(m);
    for (let j = 0; j < m; j++) {
        let [u, v] = queries[j];
        if (tin[u] > tin[v]) [u, v] = [v, u];
        const meet = lca(u, v);
        const left = meet === u ? tin[u] : tout[u];
        const right = tin[v];
        const extra = meet === u ? -1 : meet;
        ql[j] = left;
        qr[j] = right;
        qe[j] = extra;
    }
    const L = walk.length;
    let root = 1;
    while ((root + 1) * (root + 1) <= m) root++;
    const block = Math.max(1, Math.floor(L / root));
    const order = Array.from({length: m}, (_, j) => j);
    order.sort((a, b) => {
        const ba = Math.floor(ql[a] / block), bb = Math.floor(ql[b] / block);
        if (ba !== bb) return ba - bb;
        return ba % 2 === 0 ? qr[a] - qr[b] : qr[b] - qr[a];
    });
    const inc = new Array(n).fill(false), cnt = new Array(ids.size).fill(0);
    let distinct = 0;
    const answer = new Array(m);
    const flip = (pos) => {
        const x = walk[pos], c = col[x];
        if (inc[x]) {
            inc[x] = false;
            if (--cnt[c] === 0) distinct--;
        } else {
            inc[x] = true;
            if (++cnt[c] === 1) distinct++;
        }
    };
    let cl = 0, cr = -1;
    for (const idx of order) {
        while (cr < qr[idx]) flip(++cr);
        while (cl > ql[idx]) flip(--cl);
        while (cr > qr[idx]) flip(cr--);
        while (cl < ql[idx]) flip(cl++);
        let ans = distinct;
        if (qe[idx] >= 0 && cnt[col[qe[idx]]] === 0) ans++;
        answer[idx] = ans;
    }
    return answer;
}
