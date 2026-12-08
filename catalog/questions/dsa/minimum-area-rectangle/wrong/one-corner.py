def min_area_rect(points):
    # Wrong on purpose: for each diagonal pair, only the first of the two other corners is checked.
    present = {(x, y) for x, y in points}
    best = None
    for i, (x1, y1) in enumerate(points):
        for x2, y2 in points[i + 1:]:
            if x1 == x2 or y1 == y2:
                continue
            if (x1, y2) in present:
                area = abs(x1 - x2) * abs(y1 - y2)
                if best is None or area < best:
                    best = area
    return 0 if best is None else best
