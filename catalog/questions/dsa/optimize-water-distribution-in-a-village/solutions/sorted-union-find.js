function minCostToSupplyWater(wells, pipes) {
    const n = wells.length;
    // Node 0 is an imaginary source. A well at a house is a line from the source to it.
    const options = wells.map((cost, i) => [0, i + 1, cost]).concat(pipes);
    options.sort((x, y) => x[2] - y[2]);
    const parent = Array.from({ length: n + 1 }, (_, node) => node);
    const find = (x) => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    };
    let total = 0;
    for (const [a, b, cost] of options) {
        const rootA = find(a), rootB = find(b);
        if (rootA !== rootB) {
            parent[rootA] = rootB;
            total += cost;
        }
    }
    return total;
}
