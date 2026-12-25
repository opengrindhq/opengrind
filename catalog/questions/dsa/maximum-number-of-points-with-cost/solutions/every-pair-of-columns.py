def max_points(points: list[list[int]]) -> int:
    n = len(points[0])
    best = list(points[0])  # best[k]: the highest score of a path that ends at column k
    for row in points[1:]:
        next_best = []
        for c in range(n):
            # What each score above is worth once it has moved to column c.
            arriving = [best[k] - abs(c - k) for k in range(n)]
            carried = max(arriving)
            next_best.append(row[c] + carried)
        best = next_best
    return max(best)
