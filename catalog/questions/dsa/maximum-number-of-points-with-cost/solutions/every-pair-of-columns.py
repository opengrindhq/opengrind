def max_points(points: list[list[int]]) -> int:
    best = list(points[0])
    for row in points[1:]:
        best = [
            row[c] + max(best[k] - abs(c - k) for k in range(len(best)))
            for c in range(len(row))
        ]
    return max(best)
