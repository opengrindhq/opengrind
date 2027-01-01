function maxStocks(prices, amount) {
    const days = prices.map((price, i) => [price, i + 1]);
    days.sort((a, b) => a[0] - b[0]);
    let left = amount, total = 0;
    for (const [price, day] of days) {
        const affordable = Math.floor(left / price);
        const buy = Math.min(day, affordable);
        const cost = buy * price;
        total += buy;
        left -= cost;
    }
    return total;
}
