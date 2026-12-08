def is_rectangle_cover(rectangles: list[list[int]]) -> bool:
    area = 0
    left = min(r[0] for r in rectangles)
    bottom = min(r[1] for r in rectangles)
    right = max(r[2] for r in rectangles)
    top = max(r[3] for r in rectangles)
    vertices = set()
    for x1, y1, x2, y2 in rectangles:
        area += (x2 - x1) * (y2 - y1)
        # A point shared by an even number of pieces drops out; only the outer vertices of an exact fill remain.
        for point in ((x1, y1), (x1, y2), (x2, y1), (x2, y2)):
            if point in vertices:
                vertices.remove(point)
            else:
                vertices.add(point)
    outer = {(left, bottom), (left, top), (right, bottom), (right, top)}
    return area == (right - left) * (top - bottom) and vertices == outer
