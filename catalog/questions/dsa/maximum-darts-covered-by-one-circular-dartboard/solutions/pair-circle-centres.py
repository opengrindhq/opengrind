import math


def num_points(darts, r):
    r2 = r * r
    widest = 4 * r2  # the width of the board, squared

    def covered(cx, cy):
        # The small allowance keeps a dart on the edge from being lost to rounding.
        return sum((x - cx) * (x - cx) + (y - cy) * (y - cy) <= r2 + 1e-6 for x, y in darts)

    n = len(darts)
    best = 1
    for i in range(n - 1):
        xi, yi = darts[i]
        for j in range(i + 1, n):
            xj, yj = darts[j]
            dx, dy = xj - xi, yj - yi
            d2 = dx * dx + dy * dy
            if d2 > widest:
                continue
            # Both centres lie on the line through the midpoint, square to the pair, at distance h from it.
            h = math.sqrt(r2 - d2 / 4)
            d = math.sqrt(d2)
            mx, my = (xi + xj) / 2, (yi + yj) / 2
            ox, oy = -dy / d * h, dx / d * h
            first = covered(mx + ox, my + oy)
            second = covered(mx - ox, my - oy)
            best = max(best, first, second)
    return best
