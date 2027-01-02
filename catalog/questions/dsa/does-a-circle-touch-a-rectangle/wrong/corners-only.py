def check_overlap(radius, x_center, y_center, x1, y1, x2, y2):
    # Wrong on purpose: a circle can reach the middle of a side, or sit inside, and hold no corner.
    for x in (x1, x2):
        for y in (y1, y2):
            dx = x - x_center
            dy = y - y_center
            if dx * dx + dy * dy <= radius * radius:
                return True
    return False
