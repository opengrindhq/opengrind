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
        for (i++; i <= m; i += i & -i) tree[i] += d;
    };
    const prefix = (i) => {
        let s = 0;
        for (i++; i > 0; i -= i & -i) s += tree[i];
        return s;
    };
    const last = new Map();
    const answers = new Array(q).fill(0);
    let qi = 0;
    for (let pos = 0; pos < m; pos++) {
        const c = labels[order[pos]];
        if (last.has(c)) add(last.get(c), -1);
        add(pos, 1);
        last.set(c, pos);
        while (qi < q && tout[queries[byEnd[qi]]] === pos) {
            const idx = byEnd[qi];
            answers[idx] = prefix(pos) - prefix(tin[queries[idx]] - 1);
            qi++;
        }
    }
    return answers;
}
