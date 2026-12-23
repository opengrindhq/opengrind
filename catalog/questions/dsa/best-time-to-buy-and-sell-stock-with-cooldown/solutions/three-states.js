function maxProfit(prices) {
    let holding = -prices[0];
    let sold = -Infinity;
    let rest = 0;
    for (let i = 1; i < prices.length; i++) {
        const previousSold = sold;
        sold = holding + prices[i];
        const buy = rest - prices[i];
        holding = Math.max(holding, buy);
        rest = Math.max(rest, previousSold);
    }
    return Math.max(sold, rest);
}
