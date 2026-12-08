def max_profit(prices):
    buy = prices.index(min(prices))
    return max(prices[buy:]) - prices[buy]
