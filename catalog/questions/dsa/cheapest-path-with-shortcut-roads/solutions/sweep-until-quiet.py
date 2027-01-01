def cheapest_route_cost(start: list[int], goal: list[int], shortcuts: list[list[int]]) -> int:
    # Key points: the start, the goal, then the two ends of each shortcut in turn.
    points = [start, goal]
    for x1, y1, x2, y2, _ in shortcuts:
        points += [[x1, y1], [x2, y2]]
    m = len(points)
    INF = 10**18
    best = [INF] * m
    best[0] = 0
    for _ in range(m):
        before = best[:]
        for u in range(m):
            x, y = points[u]
            cost = best[u]
            best = [min(best[v], cost + abs(points[v][0] - x) + abs(points[v][1] - y)) for v in range(m)]
            # Index 2, 4, 6 and so on is the start of a shortcut, and its end is the next index.
            if u >= 2 and u % 2 == 0:
                ride = cost + shortcuts[(u - 2) // 2][4]
                best[u + 1] = min(best[u + 1], ride)
        if best == before:
            break
    return best[1]
