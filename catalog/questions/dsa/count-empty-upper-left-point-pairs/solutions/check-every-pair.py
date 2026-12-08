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
            # The pair counts only if no other point lies in the rectangle, edges included.
            if not any(ax <= px <= bx and by <= py <= ay
                       for k, (px, py) in enumerate(points) if k != i and k != j):
                count += 1
    return count
