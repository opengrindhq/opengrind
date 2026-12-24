def is_rectangle_cover(rectangles: list[list[int]]) -> bool:
    # Checks only the vertices, and never compares the area.
    left = min(r[0] for r in rectangles)
    bottom = min(r[1] for r in rectangles)
    right = max(r[2] for r in rectangles)
    top = max(r[3] for r in rectangles)
    area = 0
    box_area = (right - left) * (top - bottom)
    vertices = set()
    for x1, y1, x2, y2 in rectangles:
        area += (x2 - x1) * (y2 - y1)  # Added up, but never compared with box_area.
        for point in ((x1, y1), (x1, y2), (x2, y1), (x2, y2)):
            if point in vertices:
                vertices.remove(point)
            else:
                vertices.add(point)
    outer = {(left, bottom), (left, top), (right, bottom), (right, top)}
    return vertices == outer
