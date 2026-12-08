def max_profit(prices: list[int]) -> int:
    # Best cash in each stage. The buy stages start very low, so a buy can never be free.
    unreachable = -(10 ** 18)
    buy1, sell1, buy2, sell2 = unreachable, 0, unreachable, 0
    for price in prices:
        buy1 = max(buy1, -price)
        sell1 = max(sell1, buy1 + price)
        buy2 = max(buy2, sell1 - price)
        sell2 = max(sell2, buy2 + price)
    return sell2
