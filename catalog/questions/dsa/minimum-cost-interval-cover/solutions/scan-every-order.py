def min_cost_cover(n: int, orders: list[list[int]]) -> int:
    inf = float("inf")
    best = [inf] * (n + 1)  # best[k]: the cheapest way to serve the first k dishes
    best[0] = 0
    for k in range(1, n + 1):
        dish = k - 1
        # One total for each order: the cheapest cover before its first dish, plus its price.
        totals = [best[left] + cost if left <= dish <= right else inf for left, right, cost in orders]
        best[k] = cheapest = min(totals)
    return best[n]
