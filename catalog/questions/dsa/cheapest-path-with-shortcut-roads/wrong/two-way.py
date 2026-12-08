def cheapest_route_cost(start: list[int], goal: list[int], shortcuts: list[list[int]]) -> int:
    # Wrong on purpose: every shortcut is also treated as running from its end back to its start.
    xs = [start[0], goal[0]]
    ys = [start[1], goal[1]]
    for x1, y1, x2, y2, _ in shortcuts:
        xs += [x1, x2]
        ys += [y1, y2]
    m = len(xs)
    INF = 10**18
    best = [INF] * m
    best[0] = 0
    settled = [False] * m
    for _ in range(m):
        u = -1
        for v in range(m):
            if not settled[v] and (u == -1 or best[v] < best[u]):
                u = v
        settled[u] = True
        for v in range(m):
            walk = best[u] + abs(xs[v] - xs[u]) + abs(ys[v] - ys[u])
            best[v] = min(best[v], walk)
        if u >= 2 and u % 2 == 0:
            best[u + 1] = min(best[u + 1], best[u] + shortcuts[(u - 2) // 2][4])
        if u >= 3 and u % 2 == 1:
            best[u - 1] = min(best[u - 1], best[u] + shortcuts[(u - 3) // 2][4])
    return best[1]
