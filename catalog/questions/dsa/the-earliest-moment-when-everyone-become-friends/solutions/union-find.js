function earliestAcquaintance(n, logs) {
    const ordered = [...logs].sort((x, y) => x[0] - y[0]);
    const parent = Array.from({ length: n }, (_, i) => i);
    const root = (x) => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    };
    let groups = n;
    for (const [stamp, a, b] of ordered) {
        const rootA = root(a), rootB = root(b);
        if (rootA !== rootB) {
            parent[rootA] = rootB;
            groups--;
            if (groups === 1) return stamp;
        }
    }
    return -1;
}
