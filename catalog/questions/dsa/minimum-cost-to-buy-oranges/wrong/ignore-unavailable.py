def min_orange_cost(cost: list[int], w: int) -> int:
    # Wrong on purpose: a -1 is treated as a real price of minus one.
    INF = 10**18
    best = [0] + [INF] * w
    for x in range(1, w + 1):
        for i, price in enumerate(cost):
            size = i + 1
            if size <= x:
                rest = x - size
                total = best[rest] + price
                best[x] = min(best[x], total)
    return -1 if best[w] >= INF else best[w]
