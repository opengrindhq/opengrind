function sumSubtreeXor(parent, value) {
    const n = parent.length;
    const children = Array.from({length: n}, () => []);
    let root = 0;
    for (let i = 0; i < n; i++) {
        if (parent[i] === -1) root = i;
        else children[parent[i]].push(i);
    }
    const order = [root];
    for (let k = 0; k < order.length; k++) {
        const u = order[k];
        for (const c of children[u]) order.push(c);
    }
    const sub = value.slice();
    for (let k = n - 1; k >= 0; k--) {
        const v = order[k];
        if (v !== root) {
            const up = parent[v];
            sub[up] ^= sub[v];
        }
    }
    let total = 0;
    for (const x of sub) total += x;
    return total % 1000000007;
}
