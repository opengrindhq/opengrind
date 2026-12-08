def sort_points(points: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: sorts by y only, so points on one row keep their input order.
    return sorted(points, key=lambda p: p[1])
