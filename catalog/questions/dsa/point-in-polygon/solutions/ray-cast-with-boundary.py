def point_in_polygon(xs: list[int], ys: list[int], px: int, py: int) -> int:
    n = len(xs)
    inside = False
    for i in range(n):
        j = (i + 1) % n
        x1, y1, x2, y2 = xs[i], ys[i], xs[j], ys[j]
        # A point on this edge counts as inside.
        cross = (x2 - x1) * (py - y1) - (y2 - y1) * (px - x1)
        if cross == 0 and min(x1, x2) <= px <= max(x1, x2) and min(y1, y2) <= py <= max(y1, y2):
            return 1
        # Only edges that straddle the animal's height can be crossed by the ray to the right.
        if (y1 > py) != (y2 > py):
            # Compare the crossing's x with px exactly, by multiplying through by y2 - y1.
            lhs = (px - x1) * (y2 - y1)
            rhs = (py - y1) * (x2 - x1)
            hit = (lhs < rhs) if y2 > y1 else (lhs > rhs)
            if hit:
                inside = not inside
    return 1 if inside else 0
