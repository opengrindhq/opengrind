def is_rectangle_cover(rectangles: list[list[int]]) -> bool:
    # Only checks that the pieces add up to the bounding box.
    left = min(r[0] for r in rectangles)
    bottom = min(r[1] for r in rectangles)
    right = max(r[2] for r in rectangles)
    top = max(r[3] for r in rectangles)
    area = sum((x2 - x1) * (y2 - y1) for x1, y1, x2, y2 in rectangles)
    return area == (right - left) * (top - bottom)
