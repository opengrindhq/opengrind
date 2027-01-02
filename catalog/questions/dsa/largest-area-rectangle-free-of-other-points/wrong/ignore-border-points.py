def largest_free_rectangle(points):
    # Wrong on purpose: a point only blocks a box when it lies strictly inside, so edge points are ignored.
    occupied = {(x, y) for x, y in points}
    best = -1
    for x1, y1 in points:
        for x2, y2 in points:
            if x1 >= x2 or y1 >= y2:
                continue
            if (x1, y2) not in occupied or (x2, y1) not in occupied:
                continue
            blocked = False
            for x, y in points:
                if x1 < x < x2 and y1 < y < y2:
                    blocked = True
                    break
            area = (x2 - x1) * (y2 - y1)
            if not blocked:
                best = max(best, area)
    return best
