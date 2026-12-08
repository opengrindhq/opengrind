def max_profit(prices: list[int]) -> int:
    # Wrong on purpose: the cooldown is taken as two days, so buying waits one day longer than it should.
    n = len(prices)
    best = [0] * (n + 3)
    for i in range(n - 1, -1, -1):
        choice = best[i + 1]
        for j in range(i + 1, n):
            choice = max(choice, prices[j] - prices[i] + best[j + 3])
        best[i] = choice
    return best[0]
