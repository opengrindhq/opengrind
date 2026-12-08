def min_orange_cost(cost: list[int], w: int) -> int:
    INF = 10**18
    best = [0] + [INF] * w
    for x in range(1, w + 1):
        for i, price in enumerate(cost):
            size = i + 1
            if price == -1 or size > x:
                continue
            best[x] = min(best[x], best[x - size] + price)
    return -1 if best[w] >= INF else best[w]
