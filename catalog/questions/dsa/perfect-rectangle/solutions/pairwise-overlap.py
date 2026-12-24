def is_rectangle_cover(rectangles: list[list[int]]) -> bool:
    left = min(r[0] for r in rectangles)
    bottom = min(r[1] for r in rectangles)
    right = max(r[2] for r in rectangles)
    top = max(r[3] for r in rectangles)
    area = sum((x2 - x1) * (y2 - y1) for x1, y1, x2, y2 in rectangles)
    box_area = (right - left) * (top - bottom)
    if area != box_area:
        return False
    n = len(rectangles)
    for i in range(n - 1):
        ax1, ay1, ax2, ay2 = rectangles[i]
        for j in range(i + 1, n):
            bx1, by1, bx2, by2 = rectangles[j]
            if ax1 < bx2 and bx1 < ax2 and ay1 < by2 and by1 < ay2:
                return False
    return True
