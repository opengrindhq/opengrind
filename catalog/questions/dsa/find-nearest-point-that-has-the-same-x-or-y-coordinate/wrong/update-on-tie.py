def nearest_valid_point(x: int, y: int, points: list[list[int]]) -> int:
    # Wrong on purpose: moves on <= instead of <, so a tie returns the largest index.
    best_dist = float("inf")
    best_idx = -1
    for i, (px, py) in enumerate(points):
        if px == x or py == y:
            dist = abs(px - x) + abs(py - y)
            if dist <= best_dist:
                best_dist = dist
                best_idx = i
    return best_idx
