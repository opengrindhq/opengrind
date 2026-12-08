def check_overlap(radius, x_center, y_center, x1, y1, x2, y2):
    # Wrong on purpose: grows the rectangle by the radius on every side, so its corners are square.
    return x1 - radius <= x_center <= x2 + radius and y1 - radius <= y_center <= y2 + radius
