def paint_walls(cost, time):
    n = len(cost)
    INF = float("inf")
    best = [INF] * (n + 1)
    best[0] = 0
    for i in range(n):
        # Counts only the walls the free painter gets through, not the paid wall itself.
        gain = time[i]
        for covered in range(n, -1, -1):
            if best[covered] == INF:
                continue
            reach = min(n, covered + gain)
            best[reach] = min(best[reach], best[covered] + cost[i])
    return best[n]
