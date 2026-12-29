function minCostCover(n, orders) {
    const best = new Array(n + 1).fill(Infinity); // best[k]: the cheapest way to serve the first k dishes
    best[0] = 0;
    for (let k = 1; k <= n; k++) {
        const dish = k - 1;
        // One total for each order: the cheapest cover before its first dish, plus its price.
        const totals = orders.map(([left, right, cost]) =>
            left <= dish && dish <= right ? best[left] + cost : Infinity);
        const cheapest = totals.reduce((a, b) => Math.min(a, b), Infinity);
        best[k] = cheapest;
    }
    return best[n];
}
