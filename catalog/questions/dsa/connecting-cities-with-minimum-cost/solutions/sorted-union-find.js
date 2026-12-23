function minimumCost(n, edges) {
    const roads = [...edges].sort((a, b) => a[2] - b[2]);
    const parent = Array.from({ length: n + 1 }, (_, i) => i);
    const find = (x) => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    };
    let total = 0, joined = 0;
    for (const [u, v, cost] of roads) {
        const rootU = find(u), rootV = find(v);
        if (rootU !== rootV) {
            parent[rootU] = rootV;
            total += cost;
            joined++;
            if (joined === n - 1) break;
        }
    }
    return joined === n - 1 ? total : -1;
}
