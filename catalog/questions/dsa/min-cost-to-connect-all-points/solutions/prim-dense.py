def min_cost_connect_points(points: list[list[int]]) -> int:
    n = len(points)
    infinity = 1 << 62
    in_tree = [False] * n
    cheapest = [infinity] * n  # cheapest link from the group to each point
    link = [0] * n  # the group point that cheapest link goes to
    cheapest[0] = 0
    total = 0
    u = 0
    for _ in range(n):
        in_tree[u] = True
        total += cheapest[u]
        ux, uy = points[u]
        next_u, best = -1, infinity
        for v in range(n):
            if not in_tree[v]:
                vx, vy = points[v]
                d = abs(vx - ux) + abs(vy - uy)
                if d < cheapest[v]:
                    cheapest[v] = d
                    link[v] = u
                if cheapest[v] < best:
                    best, next_u = cheapest[v], v
        u = next_u
    return total
