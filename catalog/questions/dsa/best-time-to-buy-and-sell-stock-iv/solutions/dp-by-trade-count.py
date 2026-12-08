def max_profit(k: int, prices: list[int]) -> int:
    # sell[j]: best profit after at most j completed trades, holding nothing.
    # buy[j]: best cash after at most j buys, holding one share.
    buy = [float("-inf")] * (k + 1)
    sell = [0] * (k + 1)
    for price in prices:
        previous_sell = sell[:]
        for j in range(1, k + 1):
            buy[j] = max(buy[j], previous_sell[j - 1] - price)
            sell[j] = max(sell[j], buy[j] + price)
    return sell[k]
