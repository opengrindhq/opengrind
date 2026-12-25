def check_straight_line(coordinates: list[list[int]]) -> bool:
    # Wrong on purpose: only the first three points are compared.
    if len(coordinates) < 3:
        return True
    (x0, y0), (x1, y1), (x2, y2) = coordinates[:3]
    dx, dy = x1 - x0, y1 - y0
    across, up = x2 - x0, y2 - y0
    height = dx * up
    needed = dy * across
    return height == needed
