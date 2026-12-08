def largest_free_rectangle(points):
    occupied = {(x, y) for x, y in points}
    best = -1
    for x1, y1 in points:
        for x2, y2 in points:
            if x1 >= x2 or y1 >= y2:
                continue
            if (x1, y2) not in occupied or (x2, y1) not in occupied:
                continue
            corners = {(x1, y1), (x1, y2), (x2, y1), (x2, y2)}
            if any(x1 <= x <= x2 and y1 <= y <= y2 and (x, y) not in corners for x, y in occupied):
                continue
            best = max(best, (x2 - x1) * (y2 - y1))
    return best
