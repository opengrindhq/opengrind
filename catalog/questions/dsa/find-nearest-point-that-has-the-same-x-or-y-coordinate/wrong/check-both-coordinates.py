def nearest_valid_point(x: int, y: int, points: list[list[int]]) -> int:
    # Wrong on purpose: counts a point as valid only when both x and y match.
    for i, (px, py) in enumerate(points):
        if px == x and py == y:
            return i
    return -1
