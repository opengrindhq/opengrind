def max_profit(prices: list[int]) -> int:
    n = len(prices)
    # best[k] is the most profit available from day k onward, when we own nothing.
    best = [0] * (n + 2)
    for i in range(n - 1, -1, -1):
        choice = best[i + 1]
        for j in range(i + 1, n):
            # Buy on day i, sell on day j, then day j + 1 is cooldown and buying is allowed from day j + 2.
            choice = max(choice, prices[j] - prices[i] + best[j + 2])
        best[i] = choice
    return best[0]
