def max_profit(prices: list[int], fee: int) -> int:
    n = len(prices)
    # cash[i]: the best total after day i with no share. holding[i]: the best total after day i with one share.
    cash = [0] * n
    holding = [0] * n
    holding[0] = -prices[0]
    for i in range(1, n):
        price = prices[i]
        wait = cash[i - 1]
        keep = holding[i - 1]
        sell = keep + price - fee  # the fee is paid here, once for each trade
        buy = wait - price
        cash[i] = max(wait, sell)
        holding[i] = max(keep, buy)
    return cash[n - 1]
