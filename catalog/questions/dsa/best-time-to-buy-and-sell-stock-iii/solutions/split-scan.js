function maxProfit(prices) {
    // The buy day and sell day of the best single trade among days first to last, both included.
    function bestTrade(first, last) {
        let buy = first, sell = first, lowest = first;
        for (let day = first; day <= last; day++) {
            if (prices[day] < prices[lowest]) lowest = day;
            if (prices[day] - prices[lowest] > prices[sell] - prices[buy]) {
                buy = lowest;
                sell = day;
            }
        }
        return [buy, sell];
    }

    let bestTotal = 0;
    for (let split = 0; split < prices.length; split++) {
        const [leftBuy, leftSell] = bestTrade(0, split);
        const [rightBuy, rightSell] = bestTrade(split, prices.length - 1);
        const left = prices[leftSell] - prices[leftBuy];
        const right = prices[rightSell] - prices[rightBuy];
        const total = left + right;
        bestTotal = Math.max(bestTotal, total);
    }
    return bestTotal;
}
