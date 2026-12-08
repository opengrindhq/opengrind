def check_straight_line(coordinates: list[list[int]]) -> bool:
    x0, y0 = coordinates[0]
    x1, y1 = coordinates[1]
    dx, dy = x1 - x0, y1 - y0
    for x, y in coordinates[2:]:
        # The step to this point must match the step to the second point: their cross product is zero.
        if dx * (y - y0) != dy * (x - x0):
            return False
    return True
