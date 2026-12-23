def max_profit(k: int, prices: list[int]) -> int:
    # buy[j]: best total while holding one share, after at most j buys.
    # sell[j]: best total while holding nothing, after at most j finished trades.
    buy = [float("-inf")] * (k + 1)
    sell = [0] * (k + 1)
    for day in range(len(prices)):
        price = prices[day]
        previous_sell = sell[:]
        for j in range(1, k + 1):
            earned = previous_sell[j - 1]    # what the trades before this one made
            keep = buy[j]
            bought = earned - price
            buy[j] = max(keep, bought)
            wait = sell[j]
            sold = buy[j] + price
            sell[j] = max(wait, sold)
    return sell[k]
