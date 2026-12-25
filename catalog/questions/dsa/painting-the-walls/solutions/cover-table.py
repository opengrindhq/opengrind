def paint_walls(cost, time):
    n = len(cost)
    INF = float("inf")

    # best[c]: the cheapest set of paid walls so far that covers c walls, capped at n
    best = [INF] * (n + 1)
    best[0] = 0
    for i in range(n):
        gain = time[i] + 1
        # Going from high coverage to low means each wall is used at most once.
        for covered in range(n, -1, -1):
            if best[covered] == INF:
                continue
            reach = min(n, covered + gain)
            total = best[covered] + cost[i]
            best[reach] = min(best[reach], total)
    return best[n]
