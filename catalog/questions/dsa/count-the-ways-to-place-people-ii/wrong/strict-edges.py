def number_of_pairs(points):
    # Wrong on purpose: a point lying exactly on the fence's edge is treated as outside it.
    n = len(points)
    count = 0
    for a in range(n):
        for b in range(n):
            if a == b:
                continue
            ax, ay = points[a]
            bx, by = points[b]
            if ax > bx or ay < by:
                continue
            blocked = False
            for c in range(n):
                if c == a or c == b:
                    continue
                cx, cy = points[c]
                if ax < cx < bx and by < cy < ay:
                    blocked = True
                    break
            if not blocked:
                count += 1
    return count
