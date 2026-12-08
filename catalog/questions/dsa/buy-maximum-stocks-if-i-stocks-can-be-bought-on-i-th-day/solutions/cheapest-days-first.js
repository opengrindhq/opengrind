function maxStocks(prices, amount) {
    const days = prices.map((p, i) => [p, i + 1]);
    days.sort((a, b) => a[0] - b[0]);
    let budget = amount, total = 0;
    for (const [price, limit] of days) {
        const buy = Math.min(limit, Math.floor(budget / price));
        total += buy;
        budget -= buy * price;
    }
    return total;
}
