def check_overlap(radius: int, x_center: int, y_center: int, x1: int, y1: int, x2: int, y2: int) -> bool:
    # The rectangle point nearest the centre: each coordinate is held inside the rectangle's range.
    nearest_x = min(max(x_center, x1), x2)
    nearest_y = min(max(y_center, y1), y2)
    dx = nearest_x - x_center
    dy = nearest_y - y_center
    return dx * dx + dy * dy <= radius * radius
