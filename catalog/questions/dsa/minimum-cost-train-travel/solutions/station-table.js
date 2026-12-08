function minCost(price) {
    const n = price.length;
    const best = new Array(n).fill(0);
    for (let j = 1; j < n; j++) {
        best[j] = Infinity;
        for (let i = 0; i < j; i++) {
            best[j] = Math.min(best[j], best[i] + price[i][j]);
        }
    }
    return best[n - 1];
}
