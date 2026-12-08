def min_area_rect(points):
    # Wrong on purpose: best starts at a large sentinel, which is returned as it is when nothing is found.
    present = {(x, y) for x, y in points}
    best = 40_000 * 40_000 + 1
    for i, (x1, y1) in enumerate(points):
        for x2, y2 in points[i + 1:]:
            if x1 == x2 or y1 == y2:
                continue
            if (x1, y2) in present and (x2, y1) in present:
                best = min(best, abs(x1 - x2) * abs(y1 - y2))
    return best
