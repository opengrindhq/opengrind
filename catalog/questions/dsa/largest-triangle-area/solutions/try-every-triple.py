def largest_triangle_area(points: list[list[int]]) -> float:
    best = 0.0
    n = len(points)
    for i in range(n):
        for j in range(i + 1, n):
            for k in range(j + 1, n):
                (x1, y1), (x2, y2), (x3, y3) = points[i], points[j], points[k]
                cross = (x2 - x1) * (y3 - y1) - (x3 - x1) * (y2 - y1)
                best = max(best, abs(cross) / 2)
    return best
