def k_closest(points, k):
    # Wrong on purpose: when full, replaces the last point kept instead of the farthest one.
    kept = []
    for x, y in points:
        d = x * x + y * y
        if len(kept) < k:
            kept.append((d, x, y))
        elif d < kept[-1][0]:
            kept[-1] = (d, x, y)
    return [[x, y] for _, x, y in kept]
