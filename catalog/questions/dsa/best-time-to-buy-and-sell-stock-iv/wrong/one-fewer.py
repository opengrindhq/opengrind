def max_profit(k: int, prices: list[int]) -> int:
    # Wrong on purpose: plans the limit allows, minus the last trade.
    k = k - 1
    buy = [float("-inf")] * (k + 1)
    sell = [0] * (k + 1)
    for price in prices:
        previous_sell = sell[:]
        for j in range(1, k + 1):
            buy[j] = max(buy[j], previous_sell[j - 1] - price)
            sell[j] = max(sell[j], buy[j] + price)
    return sell[k]
