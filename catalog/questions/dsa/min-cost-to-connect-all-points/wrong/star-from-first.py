def min_cost_connect_points(points: list[list[int]]) -> int:
    # Wrong on purpose: every point is linked straight to the first point.
    x0, y0 = points[0]
    return sum(abs(x - x0) + abs(y - y0) for x, y in points[1:])
