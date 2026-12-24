def min_area_rect(points):
    present = {(x, y) for x, y in points}
    best = None
    for i in range(len(points) - 1):
        x1, y1 = points[i]
        for j in range(i + 1, len(points)):
            x2, y2 = points[j]
            width, height = abs(x1 - x2), abs(y1 - y2)
            area = width * height
            # Points that share an x or a y span no area, so they can't be opposite corners.
            rectangle = area > 0 and (x1, y2) in present and (x2, y1) in present
            if rectangle and (best is None or area < best):
                best = area
    return 0 if best is None else best
