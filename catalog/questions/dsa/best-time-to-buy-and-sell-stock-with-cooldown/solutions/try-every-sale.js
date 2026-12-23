function maxProfit(prices) {
    const n = prices.length;
    // best[k] is the most profit available from day k onward, when we own nothing.
    const best = new Array(n + 2).fill(0);
    for (let i = n - 1; i >= 0; i--) {
        const skip = best[i + 1];
        let trade = -Infinity; // best total if we buy on day i
        for (let j = i + 1; j < n; j++) {
            // Buy on day i, sell on day j, then day j + 1 is cooldown and buying is allowed from day j + 2.
            const total = prices[j] - prices[i] + best[j + 2];
            trade = Math.max(trade, total);
        }
        best[i] = Math.max(skip, trade);
    }
    return best[0];
}
