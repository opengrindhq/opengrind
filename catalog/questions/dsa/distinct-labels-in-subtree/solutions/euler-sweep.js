function distinctInSubtrees(parent, labels, queries) {
    const n = parent.length;
    const children = Array.from({ length: n }, () => []);
    for (let v = 1; v < n; v++) children[parent[v]].push(v);
    const tin = new Array(n).fill(0);
    const tout = new Array(n).fill(0);
    const order = [];
    const todo = [[0, false]];
    while (todo.length > 0) {
        const [v, done] = todo.pop();
        if (done) {
            tout[v] = order.length - 1;
            continue;
        }
        tin[v] = order.length;
        order.push(v);
        todo.push([v, true]);
        for (const c of children[v]) todo.push([c, false]);
    }
    const m = order.length;
    const q = queries.length;
    const byEnd = [...Array(q).keys()].sort((a, b) => tout[queries[a]] - tout[queries[b]]);
    const tree = new Array(m + 1).fill(0);
    const add = (i, d) => {
        for (let k = i + 1; k <= m; k += k & -k) tree[k] += d;
    };
    const prefix = (i) => {
        let s = 0;
        for (let k = i + 1; k > 0; k -= k & -k) s += tree[k];
        return s;
    };
    const last = new Map();
    const answers = new Array(q).fill(0);
    let qi = 0;
    for (let pos = 0; pos < m; pos++) {
        const label = labels[order[pos]];
        // Only the latest copy of a label keeps its 1.
        if (last.has(label)) add(last.get(label), -1);
        add(pos, 1);
        last.set(label, pos);
        while (qi < q && tout[queries[byEnd[qi]]] === pos) {
            const idx = byEnd[qi];
            const u = queries[idx];
            const upToEnd = prefix(pos);
            const before = prefix(tin[u] - 1);
            answers[idx] = upToEnd - before;
            qi++;
        }
    }
    return answers;
}
