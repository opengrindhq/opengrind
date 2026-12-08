def min_area_rect(points):
    present = {(x, y) for x, y in points}
    best = None
    for i, (x1, y1) in enumerate(points):
        for x2, y2 in points[i + 1:]:
            # Opposite corners must differ in both x and y.
            if x1 == x2 or y1 == y2:
                continue
            if (x1, y2) in present and (x2, y1) in present:
                area = abs(x1 - x2) * abs(y1 - y2)
                if best is None or area < best:
                    best = area
    return 0 if best is None else best
