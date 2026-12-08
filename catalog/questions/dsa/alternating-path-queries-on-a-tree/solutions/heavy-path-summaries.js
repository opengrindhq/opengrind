const EMPTY = {empty: true, ok: false, first: 0, last: 0, fdir: 0, ldir: 0};

function leafSeg(x) {
    return {empty: false, ok: true, first: x, last: x, fdir: 0, ldir: 0};
}

function mergeSeg(a, b) {
    if (a.empty) return b;
    if (b.empty) return a;
    if (!a.ok || !b.ok) return {empty: false, ok: false, first: a.first, last: b.last, fdir: 0, ldir: 0};
    const d = Math.sign(b.first - a.last);
    const ok = d !== 0 && d !== a.ldir && d !== b.fdir;
    return {
        empty: false,
        ok,
        first: a.first,
        last: b.last,
        fdir: a.fdir !== 0 ? a.fdir : d,
        ldir: b.ldir !== 0 ? b.ldir : d
    };
}

function flipSeg(a) {
    if (a.empty) return a;
    return {empty: false, ok: a.ok, first: a.last, last: a.first, fdir: -a.ldir, ldir: -a.fdir};
}

function buildTree(t, vals, node, lo, hi) {
    if (lo === hi) {
        t[node] = leafSeg(vals[lo]);
        return;
    }
    const mid = Math.floor((lo + hi) / 2);
    buildTree(t, vals, 2 * node, lo, mid);
    buildTree(t, vals, 2 * node + 1, mid + 1, hi);
    t[node] = mergeSeg(t[2 * node], t[2 * node + 1]);
}

function setValue(t, node, lo, hi, i, x) {
    if (lo === hi) {
        t[node] = leafSeg(x);
        return;
    }
    const mid = Math.floor((lo + hi) / 2);
    if (i <= mid) setValue(t, 2 * node, lo, mid, i, x);
    else setValue(t, 2 * node + 1, mid + 1, hi, i, x);
    t[node] = mergeSeg(t[2 * node], t[2 * node + 1]);
}

function querySeg(t, node, lo, hi, l, r) {
    if (r < lo || hi < l) return EMPTY;
    if (l <= lo && hi <= r) return t[node];
    const mid = Math.floor((lo + hi) / 2);
    return mergeSeg(querySeg(t, 2 * node, lo, mid, l, r), querySeg(t, 2 * node + 1, mid + 1, hi, l, r));
}

function alternatingPathQueries(heights, edges, queries) {
    const n = heights.length;
    const adj = Array.from({length: n}, () => []);
    for (let i = 0; i < edges.length; i += 2) {
        adj[edges[i]].push(edges[i + 1]);
        adj[edges[i + 1]].push(edges[i]);
    }
    const parent = new Array(n).fill(-1);
    const depth = new Array(n).fill(0);
    const order = [];
    const seen = new Array(n).fill(false);
    seen[0] = true;
    const todo = [0];
    while (todo.length > 0) {
        const v = todo.pop();
        order.push(v);
        for (const w of adj[v]) {
            if (!seen[w]) {
                seen[w] = true;
                parent[w] = v;
                depth[w] = depth[v] + 1;
                todo.push(w);
            }
        }
    }
    const sz = new Array(n).fill(1);
    const heavy = new Array(n).fill(-1);
    for (let k = n - 1; k >= 0; k--) {
        const v = order[k];
        const p = parent[v];
        if (p >= 0) {
            sz[p] += sz[v];
            if (heavy[p] === -1 || sz[v] > sz[heavy[p]]) heavy[p] = v;
        }
    }
    const head = new Array(n).fill(0);
    const pos = new Array(n).fill(0);
    let cur = 0;
    const work = [0];
    while (work.length > 0) {
        const top = work.pop();
        for (let u = top; u !== -1; u = heavy[u]) {
            head[u] = top;
            pos[u] = cur++;
            for (const w of adj[u]) {
                if (w !== parent[u] && w !== heavy[u]) work.push(w);
            }
        }
    }
    const values = new Array(n).fill(0);
    for (let v = 0; v < n; v++) values[pos[v]] = heights[v];
    const tree = new Array(4 * n).fill(null);
    buildTree(tree, values, 1, 0, n - 1);
    const answers = [];
    for (let i = 0; i < queries.length; i += 3) {
        const kind = queries[i], x = queries[i + 1], y = queries[i + 2];
        if (kind === 1) {
            setValue(tree, 1, 0, n - 1, pos[x], y);
            continue;
        }
        let left = EMPTY, right = EMPTY;
        let a = x, b = y;
        while (head[a] !== head[b]) {
            if (depth[head[a]] >= depth[head[b]]) {
                left = mergeSeg(left, flipSeg(querySeg(tree, 1, 0, n - 1, pos[head[a]], pos[a])));
                a = parent[head[a]];
            } else {
                right = mergeSeg(querySeg(tree, 1, 0, n - 1, pos[head[b]], pos[b]), right);
                b = parent[head[b]];
            }
        }
        const middle = pos[a] >= pos[b]
            ? flipSeg(querySeg(tree, 1, 0, n - 1, pos[b], pos[a]))
            : querySeg(tree, 1, 0, n - 1, pos[a], pos[b]);
        const total = mergeSeg(mergeSeg(left, middle), right);
        answers.push(total.empty || total.ok);
    }
    return answers;
}
