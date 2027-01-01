def clamp(value: int, low: int, high: int) -> int:
    # The number from low to high that is closest to value.
    return min(max(value, low), high)


def check_overlap(radius: int, x_center: int, y_center: int, x1: int, y1: int, x2: int, y2: int) -> bool:
    limit = radius * radius
    # The rectangle's nearest point to the centre, one direction at a time.
    nearest_x = clamp(x_center, x1, x2)
    nearest_y = clamp(y_center, y1, y2)
    dx = nearest_x - x_center
    dy = nearest_y - y_center
    squared = dx * dx + dy * dy
    return squared <= limit
