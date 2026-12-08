def largest_triangle_area(points: list[list[int]]) -> float:
    # Wrong on purpose: keeps the signed cross product, so clockwise triangles count as negative.
    best = float("-inf")
    n = len(points)
    for i in range(n):
        for j in range(i + 1, n):
            for k in range(j + 1, n):
                (x1, y1), (x2, y2), (x3, y3) = points[i], points[j], points[k]
                cross = (x2 - x1) * (y3 - y1) - (x3 - x1) * (y2 - y1)
                best = max(best, cross / 2)
    return best
