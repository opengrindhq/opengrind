function minHospitalCost(cities, roads, hospitalCost) {
    const hub = cities;
    const parent = [];
    for (let i = 0; i <= cities; i++) parent.push(i);
    const find = (x) => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    };
    const edges = roads.map(([a, b, cost]) => [cost, a, b]);
    for (let c = 0; c < cities; c++) edges.push([hospitalCost, c, hub]);
    edges.sort((x, y) => x[0] - y[0]);
    let total = 0;
    for (const [cost, a, b] of edges) {
        const rootA = find(a), rootB = find(b);
        if (rootA !== rootB) {
            parent[rootA] = rootB;
            total += cost;
        }
    }
    return total;
}
