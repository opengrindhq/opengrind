def check_straight_line(coordinates: list[list[int]]) -> bool:
    x0, y0 = coordinates[0]
    x1, y1 = coordinates[1]
    dx, dy = x1 - x0, y1 - y0
    for x, y in coordinates[2:]:
        across, up = x - x0, y - y0
        # Repeat this point's step dx times and the first step across times.
        # Both walks then go equally far across, so on one line they end equally high.
        height = dx * up
        needed = dy * across
        if height != needed:
            return False
    return True
