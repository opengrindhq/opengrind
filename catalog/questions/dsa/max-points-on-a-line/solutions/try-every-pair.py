def max_points(points: list[list[int]]) -> int:
    n = len(points)
    best = min(n, 2)
    for i in range(n):
        x1, y1 = points[i]
        for j in range(i + 1, n):
            x2, y2 = points[j]
            dx, dy = x2 - x1, y2 - y1
            count = sum(1 for x, y in points if dx * (y - y1) == dy * (x - x1))
            best = max(best, count)
    return best
