def min_cost_cover(n: int, orders: list[list[int]]) -> int:
    # Wrong on purpose: always buy the cheapest order that serves the first unserved dish.
    cur = 0
    total = 0
    while cur < n:
        best = None
        for left, right, cost in orders:
            if left <= cur <= right and (best is None or cost < best[0]):
                best = (cost, right)
        total += best[0]
        cur = best[1] + 1
    return total
