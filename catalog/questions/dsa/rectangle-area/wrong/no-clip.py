def area(x1, y1, x2, y2):
    return (x2 - x1) * (y2 - y1)


def compute_area(ax1, ay1, ax2, ay2, bx1, by1, bx2, by2):
    area_a = area(ax1, ay1, ax2, ay2)
    area_b = area(bx1, by1, bx2, by2)
    total = area_a + area_b
    left, right = max(ax1, bx1), min(ax2, bx2)
    bottom, top = max(ay1, by1), min(ay2, by2)
    # Bug: neither shared side is clipped at zero.
    shared_width = right - left
    shared_height = top - bottom
    shared_area = shared_width * shared_height
    covered = total - shared_area
    return covered
