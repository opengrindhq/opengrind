import math


def num_points(darts, r):
    n = len(darts)
    best = 1
    r2 = r * r
    for i in range(n):
        xi, yi = darts[i]
        for j in range(i + 1, n):
            xj, yj = darts[j]
            dx, dy = xj - xi, yj - yi
            d2 = dx * dx + dy * dy
            if d2 > 4 * r2:
                continue
            # Both centres lie on the line through the midpoint, square to the pair, at distance h from it.
            h = math.sqrt(r2 - d2 / 4)
            d = math.sqrt(d2)
            mx, my = (xi + xj) / 2, (yi + yj) / 2
            ox, oy = -dy / d * h, dx / d * h
            for cx, cy in ((mx + ox, my + oy), (mx - ox, my - oy)):
                count = 0
                for x, y in darts:
                    if (x - cx) * (x - cx) + (y - cy) * (y - cy) <= r2 + 1e-6:
                        count += 1
                if count > best:
                    best = count
    return best
