def compute_area(ax1, ay1, ax2, ay2, bx1, by1, bx2, by2):
    area_a = (ax2 - ax1) * (ay2 - ay1)
    area_b = (bx2 - bx1) * (by2 - by1)
    # Bug: neither shared side is clipped at zero.
    shared_width = min(ax2, bx2) - max(ax1, bx1)
    shared_height = min(ay2, by2) - max(ay1, by1)
    return area_a + area_b - shared_width * shared_height
