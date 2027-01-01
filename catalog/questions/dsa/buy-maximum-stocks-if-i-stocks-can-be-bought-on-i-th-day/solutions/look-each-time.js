function maxStocks(prices, amount) {
    const unused = prices.map((_, i) => i + 1);
    let left = amount, total = 0;
    while (unused.length > 0) {
        let at = 0;
        for (let k = 1; k < unused.length; k++) {
            if (prices[unused[k] - 1] < prices[unused[at] - 1]) {
                at = k;
            }
        }
        const day = unused[at];
        const price = prices[day - 1];
        if (price > left) {
            break;
        }
        unused.splice(at, 1);
        const affordable = Math.floor(left / price);
        const buy = Math.min(day, affordable);
        const cost = buy * price;
        total += buy;
        left -= cost;
    }
    return total;
}
