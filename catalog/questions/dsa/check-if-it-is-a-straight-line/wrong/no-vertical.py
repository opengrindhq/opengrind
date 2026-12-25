def check_straight_line(coordinates: list[list[int]]) -> bool:
    # Wrong on purpose: a line straight up and down is treated as not straight.
    x0, y0 = coordinates[0]
    x1, y1 = coordinates[1]
    if x1 == x0:
        return False
    dx, dy = x1 - x0, y1 - y0
    for x, y in coordinates[2:]:
        across, up = x - x0, y - y0
        height = dx * up
        needed = dy * across
        if height != needed:
            return False
    return True
