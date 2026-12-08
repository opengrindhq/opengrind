def nearest_valid_point(x: int, y: int, points: list[list[int]]) -> int:
    # Wrong on purpose: requires point to match both x and y.
    for i, (px, py) in enumerate(points):
        if px == x and py == y:
            return i
    return -1
