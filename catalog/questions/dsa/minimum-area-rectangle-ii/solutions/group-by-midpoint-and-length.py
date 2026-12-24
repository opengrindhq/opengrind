def min_area_free_rect(points: list[list[int]]) -> float:
    # Each pair of points is a possible diagonal, stored under its coordinate sums and squared length.
    groups: dict[tuple[int, int, int], list[tuple[int, int]]] = {}
    best = None
    for i in range(len(points)):
        for j in range(i + 1, len(points)):
            p, q = points[i], points[j]
            dx, dy = q[0] - p[0], q[1] - p[1]
            sum_x, sum_y = p[0] + q[0], p[1] + q[1]
            length2 = dx * dx + dy * dy
            key = (sum_x, sum_y, length2)
            for ex, ey in groups.get(key, []):
                # Two diagonals in one group form a rectangle; its area is half their cross product.
                area = abs(dx * ey - dy * ex) / 2
                if best is None or area < best:
                    best = area
            groups.setdefault(key, []).append((dx, dy))
    return 0.0 if best is None else best
