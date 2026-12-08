function findSubtreeSizes(parent, s) {
    const n = parent.length;
    const children = Array.from({length: n}, () => []);
    for (let i = 1; i < n; i++) children[parent[i]].push(i);

    // latest[c] is the deepest node on the current path whose letter is c, or -1.
    const latest = new Array(26).fill(-1);
    const saved = new Array(n).fill(-1);
    const newParent = new Array(n).fill(-1);
    const order = [];
    const stack = [0];
    while (stack.length > 0) {
        const v = stack.pop();
        if (v < 0) {
            const node = ~v;
            latest[s.charCodeAt(node) - 97] = saved[node];
            continue;
        }
        const c = s.charCodeAt(v) - 97;
        const nearest = latest[c];
        newParent[v] = nearest !== -1 ? nearest : parent[v];
        order.push(v);
        saved[v] = nearest;
        latest[c] = v;
        stack.push(~v);
        for (const w of children[v]) stack.push(w);
    }

    const size = new Array(n).fill(1);
    for (let k = n - 1; k >= 0; k--) {
        const v = order[k];
        if (newParent[v] !== -1) size[newParent[v]] += size[v];
    }
    return size;
}
