def area(x1, y1, x2, y2):
    return (x2 - x1) * (y2 - y1)


def compute_area(ax1, ay1, ax2, ay2, bx1, by1, bx2, by2):
    area_a = area(ax1, ay1, ax2, ay2)
    area_b = area(bx1, by1, bx2, by2)
    total = area_a + area_b

    # The shared part starts where the later rectangle starts and ends where the earlier one ends.
    left, right = max(ax1, bx1), min(ax2, bx2)
    bottom, top = max(ay1, by1), min(ay2, by2)
    # A negative side is a gap between the rectangles, so nothing is shared.
    shared_width = max(0, right - left)
    shared_height = max(0, top - bottom)
    shared_area = shared_width * shared_height

    covered = total - shared_area
    return covered
