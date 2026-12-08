def min_area_free_rect(points: list[list[int]]) -> float:
    # Wrong on purpose: accepts only rectangles whose sides run parallel to the axes.
    pts = {(x, y) for x, y in points}
    best = None
    for x1, y1 in pts:
        for x2, y2 in pts:
            if x2 > x1 and y2 > y1 and (x1, y2) in pts and (x2, y1) in pts:
                area = (x2 - x1) * (y2 - y1)
                if best is None or area < best:
                    best = area
    return 0.0 if best is None else float(best)
