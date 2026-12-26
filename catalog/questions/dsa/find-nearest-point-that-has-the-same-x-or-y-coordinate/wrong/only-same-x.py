def nearest_valid_point(x: int, y: int, points: list[list[int]]) -> int:
    # Wrong on purpose: checks only the vertical line, and forgets the points that share y.
    best_dist = float("inf")
    best_idx = -1
    for i, (px, py) in enumerate(points):
        if px == x:
            dist = abs(py - y)
            if dist < best_dist:
                best_dist = dist
                best_idx = i
    return best_idx
