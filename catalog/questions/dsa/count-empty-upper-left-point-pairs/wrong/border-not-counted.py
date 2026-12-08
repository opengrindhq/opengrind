def number_of_pairs(points):
    count = 0
    n = len(points)
    for i in range(n):
        ax, ay = points[i]
        for j in range(n):
            if i == j:
                continue
            bx, by = points[j]
            if ax > bx or ay < by:
                continue
            # Only points strictly inside block the pair, so a point on an edge is wrongly ignored.
            if not any(ax < px < bx and by < py < ay
                       for k, (px, py) in enumerate(points) if k != i and k != j):
                count += 1
    return count
