def k_closest(points, k):
    keep = []
    for i, (xi, yi) in enumerate(points):
        di = xi * xi + yi * yi
        nearer = 0
        for j, (xj, yj) in enumerate(points):
            dj = xj * xj + yj * yj
            # A tie counts as nearer only when the other point comes earlier in the list.
            if dj < di or (dj == di and j < i):
                nearer += 1
        if nearer < k:
            keep.append([xi, yi])
    return keep
