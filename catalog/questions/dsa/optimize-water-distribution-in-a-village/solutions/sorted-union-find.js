function minCostToSupplyWater(wells, pipes) {
    const n = wells.length;
    // House 0 is the imaginary source: an option from it to a house is that house's well.
    const options = wells.map((cost, i) => [cost, 0, i + 1]);
    for (const [a, b, cost] of pipes) options.push([cost, a, b]);
    options.sort((x, y) => x[0] - y[0]);
    const parent = Array.from({ length: n + 1 }, (_, i) => i);
    const find = (x) => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    };
    let total = 0;
    for (const [cost, a, b] of options) {
        const ra = find(a), rb = find(b);
        if (ra !== rb) {
            parent[ra] = rb;
            total += cost;
        }
    }
    return total;
}
