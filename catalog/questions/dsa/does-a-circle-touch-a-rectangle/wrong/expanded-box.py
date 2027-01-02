def between(value, low, high):
    return low <= value <= high


def check_overlap(radius, x_center, y_center, x1, y1, x2, y2):
    # Wrong on purpose: grows the rectangle by the radius on every side, so its corners are square.
    left, right = x1 - radius, x2 + radius
    bottom, top = y1 - radius, y2 + radius
    fits_across = between(x_center, left, right)
    fits_up = between(y_center, bottom, top)
    return fits_across and fits_up
