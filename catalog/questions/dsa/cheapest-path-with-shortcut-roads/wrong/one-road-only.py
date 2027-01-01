def cheapest_route_cost(start: list[int], goal: list[int], shortcuts: list[list[int]]) -> int:
    # Wrong on purpose: compares walking all the way with routes that ride one shortcut, never two.
    best = abs(goal[0] - start[0]) + abs(goal[1] - start[1])
    for x1, y1, x2, y2, cost in shortcuts:
        to_road = abs(x1 - start[0]) + abs(y1 - start[1])
        from_road = abs(goal[0] - x2) + abs(goal[1] - y2)
        best = min(best, to_road + cost + from_road)
    return best
