def min_time_to_visit_all_points(points: list[list[int]]) -> int:
    # Wrong on purpose: adds the horizontal and vertical gaps, as if diagonal steps did not exist.
    total = 0
    for (x1, y1), (x2, y2) in zip(points, points[1:]):
        total += abs(x2 - x1) + abs(y2 - y1)
    return total
