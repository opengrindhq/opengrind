function minMaxPath(n, edges, source, target) {
    const parent = Array.from({length: n}, (_, i) => i);
    const root = (x) => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    };
    const ordered = [...edges].sort((p, q) => p[2] - q[2]);
    for (const [a, b, w] of ordered) {
        const rootA = root(a), rootB = root(b);
        if (rootA !== rootB) parent[rootA] = rootB;
        const rootSource = root(source), rootTarget = root(target);
        if (rootSource === rootTarget) return w;
    }
    return -1;
}
