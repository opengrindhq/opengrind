def sort_points(points: list[list[int]]) -> list[list[int]]:
    return sorted(points, key=lambda p: (p[1], p[0]))
