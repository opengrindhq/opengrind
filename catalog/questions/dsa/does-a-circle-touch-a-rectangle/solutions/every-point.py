def check_overlap(radius: int, x_center: int, y_center: int, x1: int, y1: int, x2: int, y2: int) -> bool:
    limit = radius * radius
    smallest = None
    # The corners and the centre are whole numbers, so the rectangle's nearest point is one too.
    for x in range(x1, x2 + 1):
        for y in range(y1, y2 + 1):
            dx = x - x_center
            dy = y - y_center
            squared = dx * dx + dy * dy
            if smallest is None or squared < smallest:
                smallest = squared
    return smallest is not None and smallest <= limit
