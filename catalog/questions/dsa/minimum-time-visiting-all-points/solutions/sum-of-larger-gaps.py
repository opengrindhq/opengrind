def min_time_to_visit_all_points(points: list[list[int]]) -> int:
    total = 0
    for (x1, y1), (x2, y2) in zip(points, points[1:]):
        total += max(abs(x2 - x1), abs(y2 - y1))
    return total
