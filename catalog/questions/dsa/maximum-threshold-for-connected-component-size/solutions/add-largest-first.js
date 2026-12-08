function maxThreshold(sizes, edges, k) {
    const n = sizes.length;
    const adj = Array.from({length: n}, () => []);
    for (const [u, v] of edges) {
        adj[u].push(v);
        adj[v].push(u);
    }
    const parent = Array.from({length: n}, (_, i) => i);
    const group = new Array(n).fill(1);
    const added = new Array(n).fill(false);
    const root = (x) => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    };
    const order = Array.from({length: n}, (_, i) => i).sort((a, b) => sizes[b] - sizes[a]);
    for (const v of order) {
        added[v] = true;
        for (const w of adj[v]) {
            if (!added[w]) continue;
            let a = root(v), b = root(w);
            if (a === b) continue;
            if (group[a] < group[b]) [a, b] = [b, a];
            parent[b] = a;
            group[a] += group[b];
        }
        if (group[root(v)] >= k) return sizes[v];
    }
    return -1;
}
