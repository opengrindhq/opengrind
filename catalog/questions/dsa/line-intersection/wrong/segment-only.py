def line_intersection(a, b, p, q):
    # Wrong on purpose: the lines are treated as segments, so crossings past either pair of points are rejected.
    d1x, d1y = b[0] - a[0], b[1] - a[1]
    d2x, d2y = q[0] - p[0], q[1] - p[1]
    denom = d1x * d2y - d1y * d2x
    if denom == 0:
        return [-1.0, -1.0]
    t = ((p[0] - a[0]) * d2y - (p[1] - a[1]) * d2x) / denom
    s = ((p[0] - a[0]) * d1y - (p[1] - a[1]) * d1x) / denom
    if not (0 <= t <= 1 and 0 <= s <= 1):
        return [-1.0, -1.0]
    return [a[0] + t * d1x, a[1] + t * d1y]
