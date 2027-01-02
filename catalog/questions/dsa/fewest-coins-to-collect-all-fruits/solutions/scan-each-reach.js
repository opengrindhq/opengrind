function minimumCoins(prices) {
    const n = prices.length;
    // cost[f] is the fewest coins to own fruits f up to n, given that fruit f is bought. Past the end, cost is 0.
    const cost = new Array(n + 2).fill(0);
    for (let f = n; f >= 1; f--) {
        const price = prices[f - 1];
        const reach = Math.min(2 * f + 1, n + 1); // the next purchase comes no later than this; n + 1 means there is none
        let pick = f + 1;
        for (let other = f + 2; other <= reach; other++) {
            if (cost[other] < cost[pick]) {
                pick = other;
            }
        }
        const total = price + cost[pick];
        cost[f] = total;
    }
    return cost[1];
}
