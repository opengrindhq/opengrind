from itertools import combinations


def min_area_rect(points):
    best = None
    for quad in combinations(points, 4):
        xs = sorted(p[0] for p in quad)
        ys = sorted(p[1] for p in quad)
        # Two x values, each used by two corners, and two y values, each used by two corners.
        if xs[0] == xs[1] and xs[2] == xs[3] and xs[0] != xs[2] and ys[0] == ys[1] and ys[2] == ys[3] and ys[0] != ys[2]:
            area = (xs[2] - xs[0]) * (ys[2] - ys[0])
            if best is None or area < best:
                best = area
    return 0 if best is None else best
