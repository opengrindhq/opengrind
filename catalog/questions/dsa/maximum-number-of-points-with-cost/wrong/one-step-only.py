def max_points(points: list[list[int]]) -> int:
    # Wrong on purpose: between rows, only moves of one column left or right are allowed.
    best = list(points[0])
    for row in points[1:]:
        n = len(row)
        best = [
            row[c] + max(best[k] - abs(c - k) for k in range(max(0, c - 1), min(n, c + 2)))
            for c in range(n)
        ]
    return max(best)
