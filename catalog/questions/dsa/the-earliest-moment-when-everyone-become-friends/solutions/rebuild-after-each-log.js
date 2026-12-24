function earliestAcquaintance(n, logs) {
    const ordered = [...logs].sort((x, y) => x[0] - y[0]);
    for (let end = 0; end < ordered.length; end++) {
        const parent = Array.from({ length: n }, (_, i) => i);
        const root = (x) => {
            while (parent[x] !== x) x = parent[x];
            return x;
        };
        let groups = n;
        for (let k = 0; k <= end; k++) {
            const [, a, b] = ordered[k];
            const rootA = root(a), rootB = root(b);
            if (rootA !== rootB) {
                parent[rootA] = rootB;
                groups--;
            }
        }
        if (groups === 1) return ordered[end][0];
    }
    return -1;
}
