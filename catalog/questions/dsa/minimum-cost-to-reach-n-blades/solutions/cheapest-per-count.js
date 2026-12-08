function minCost(n, a, b) {
    const cost = new Array(n + 1).fill(0);
    cost[1] = a;
    for (let i = 2; i <= n; i++) {
        cost[i] = cost[i - 1] + a;
        if (i % 2 === 0) cost[i] = Math.min(cost[i], cost[i / 2] + b);
    }
    return cost[n];
}
