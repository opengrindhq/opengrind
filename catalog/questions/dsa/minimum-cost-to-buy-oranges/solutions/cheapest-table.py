def min_orange_cost(cost: list[int], w: int) -> int:
    INF = 10**18  # no way to buy this weight found
    best = [0] + [INF] * w  # best[x] is the lowest price for exactly x kg
    for x in range(1, w + 1):
        for i, price in enumerate(cost):
            size = i + 1
            if price == -1 or size > x:
                continue
            rest = x - size  # smaller than x, so best[rest] is final
            total = best[rest] + price
            best[x] = min(best[x], total)
    return -1 if best[w] >= INF else best[w]
