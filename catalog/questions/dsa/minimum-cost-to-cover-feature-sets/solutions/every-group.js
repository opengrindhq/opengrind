function minCosts(cost, features) {
    const n = cost.length;
    const INF = 1000000000;
    // best[k] is the cheapest total of k models that have both features between them.
    const best = new Array(n + 1).fill(INF);
    // Each number pick is one group: its bit i says whether model i is in it.
    for (let pick = 1; pick < 2 ** n; pick++) {
        const group = [];
        for (let i = 0; i < n; i++) {
            if (Math.floor(pick / 2 ** i) % 2 === 1) {
                group.push(i);
            }
        }
        const count = group.length;
        let total = 0;
        let covers = 0;
        for (const i of group) {
            total += cost[i];
            covers |= features[i];
        }
        if (covers === 3 && total < best[count]) {
            best[count] = total;
        }
    }
    const result = [];
    for (let k = 1; k <= n; k++) {
        result.push(best[k] < INF ? best[k] : -1);
    }
    return result;
}
