def max_profit(prices: list[int], fee: int) -> int:
    cash = 0                 # best total so far, holding no share
    holding = -prices[0]     # best total so far, holding one share
    for price in prices[1:]:
        # Work out both moves from the totals of the day before, then update.
        sell = holding + price - fee  # the fee is paid here, once for each trade
        buy = cash - price
        cash = max(cash, sell)
        holding = max(holding, buy)
    return cash
