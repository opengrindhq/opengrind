def max_profit(prices: list[int]) -> int:
    # Wrong on purpose: takes every rise, which needs no cooldown between a sale and the next buy.
    profit = 0
    for i in range(1, len(prices)):
        if prices[i] > prices[i - 1]:
            profit += prices[i] - prices[i - 1]
    return profit
