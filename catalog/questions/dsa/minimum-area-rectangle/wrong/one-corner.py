def min_area_rect(points):
    # Wrong on purpose: for each diagonal pair, only the first of the two other corners is checked.
    present = {(x, y) for x, y in points}
    best = None
    for i in range(len(points) - 1):
        x1, y1 = points[i]
        for x2, y2 in points[i + 1:]:
            area = abs(x1 - x2) * abs(y1 - y2)
            rectangle = area > 0 and (x1, y2) in present
            if rectangle and (best is None or area < best):
                best = area
    return 0 if best is None else best
