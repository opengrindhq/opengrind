def max_profit(prices):
    sell = prices.index(max(prices))
    return prices[sell] - min(prices[:sell + 1])
