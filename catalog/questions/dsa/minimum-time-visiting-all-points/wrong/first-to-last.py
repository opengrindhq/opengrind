def min_time_to_visit_all_points(points: list[list[int]]) -> int:
    # Wrong on purpose: measures one straight line from the first point to the last.
    x1, y1 = points[0]
    x2, y2 = points[-1]
    return max(abs(x2 - x1), abs(y2 - y1))
