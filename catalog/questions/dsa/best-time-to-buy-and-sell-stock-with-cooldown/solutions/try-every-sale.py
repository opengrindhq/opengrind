def max_profit(prices: list[int]) -> int:
    n = len(prices)
    # best[k] is the most profit available from day k onward, when we own nothing.
    best = [0] * (n + 2)
    for i in range(n - 1, -1, -1):
        skip = best[i + 1]
        trade = float("-inf")     # best total if we buy on day i
        sell = i                  # the sale day that gives it
        after = 0                 # what the days after its cooldown add
        for j in range(i + 1, n):
            # Buy on day i, sell on day j, then day j + 1 is cooldown and buying is allowed from day j + 2.
            total = prices[j] - prices[i] + best[j + 2]
            if total > trade:
                trade, sell, after = total, j, best[j + 2]
        best[i] = max(skip, trade)
    return best[0]
