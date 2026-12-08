def min_cost_connect_points(points: list[list[int]]) -> int:
    # Wrong on purpose: each point is linked to the one before it in the list, whatever the distance.
    total = 0
    for (x1, y1), (x2, y2) in zip(points, points[1:]):
        total += abs(x1 - x2) + abs(y1 - y2)
    return total
