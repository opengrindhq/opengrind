def point_in_polygon(xs: list[int], ys: list[int], px: int, py: int) -> int:
    # Wrong on purpose: the crossing count alone, with no check for points lying on the fence.
    n = len(xs)
    inside = False
    for i in range(n):
        j = (i + 1) % n
        x1, y1, x2, y2 = xs[i], ys[i], xs[j], ys[j]
        spans = (y1 > py) != (y2 > py)
        if spans:
            lhs = (px - x1) * (y2 - y1)
            rhs = (py - y1) * (x2 - x1)
            hit = (lhs < rhs) if y2 > y1 else (lhs > rhs)
            if hit:
                inside = not inside
    return 1 if inside else 0
