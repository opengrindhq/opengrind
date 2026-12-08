def max_profit(present: list[int], future: list[int], budget: int) -> int:
    # best[money] is the most profit from the stocks seen so far, spending at most money.
    best = [0] * (budget + 1)
    for cost, sell in zip(present, future):
        profit = sell - cost
        if profit <= 0:
            continue
        for money in range(budget, cost - 1, -1):
            best[money] = max(best[money], best[money - cost] + profit)
    return best[budget]
