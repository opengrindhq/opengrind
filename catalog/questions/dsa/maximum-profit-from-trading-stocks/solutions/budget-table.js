function maxProfit(present, future, budget) {
    const best = new Array(budget + 1).fill(0);
    for (let i = 0; i < present.length; i++) {
        const profit = future[i] - present[i];
        if (profit <= 0) continue;
        for (let money = budget; money >= present[i]; money--) {
            best[money] = Math.max(best[money], best[money - present[i]] + profit);
        }
    }
    return best[budget];
}
