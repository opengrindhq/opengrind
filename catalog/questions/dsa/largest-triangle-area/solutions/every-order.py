def largest_triangle_area(points: list[list[int]]) -> float:
    best = 0.0
    n = len(points)
    for i in range(n):
        for j in range(n):
            for k in range(n):
                if i == j or i == k or j == k:
                    continue
                (x1, y1), (x2, y2), (x3, y3) = points[i], points[j], points[k]
                dx1, dy1 = x2 - x1, y2 - y1
                dx2, dy2 = x3 - x1, y3 - y1
                cross = dx1 * dy2 - dx2 * dy1
                area = abs(cross) / 2
                best = max(best, area)
    return best
