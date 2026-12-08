function minMaxPath(n, edges, source, target) {
    const parent = Array.from({length: n}, (_, i) => i);
    const root = (x) => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    };
    const sorted = [...edges].sort((p, q) => p[2] - q[2]);
    for (const [a, b, w] of sorted) {
        const ra = root(a), rb = root(b);
        if (ra !== rb) parent[ra] = rb;
        if (root(source) === root(target)) return w;
    }
    return -1;
}
