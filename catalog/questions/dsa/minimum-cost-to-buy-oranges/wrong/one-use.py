def min_orange_cost(cost: list[int], w: int) -> int:
    # Wrong on purpose: each packet type can be bought at most once.
    INF = 10**18
    best = [0] + [INF] * w
    for i, price in enumerate(cost):
        size = i + 1
        if price == -1:
            continue
        for x in range(w, size - 1, -1):
            best[x] = min(best[x], best[x - size] + price)
    return -1 if best[w] >= INF else best[w]
