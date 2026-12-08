function earliestAcquaintance(n, logs) {
    logs.sort((x, y) => x[0] - y[0]);
    const parent = Array.from({ length: n }, (_, i) => i);
    const root = (x) => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    };
    let groups = n;
    for (const [stamp, a, b] of logs) {
        const ra = root(a), rb = root(b);
        if (ra !== rb) {
            parent[ra] = rb;
            groups--;
            if (groups === 1) return stamp;
        }
    }
    return -1;
}
