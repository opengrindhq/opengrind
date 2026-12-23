def min_time_to_visit_all_points(points: list[list[int]]) -> int:
    total = 0
    for i in range(1, len(points)):
        x1, y1 = points[i - 1]
        x2, y2 = points[i]
        dx = abs(x2 - x1)
        dy = abs(y2 - y1)
        seconds = max(dx, dy)
        total += seconds
    return total
