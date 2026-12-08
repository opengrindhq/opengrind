def min_area_free_rect(points: list[list[int]]) -> float:
    # Each pair of points is a candidate diagonal, stored under its midpoint sum and squared length.
    groups: dict[tuple[int, int, int], list[tuple[int, int]]] = {}
    best = None
    for i in range(len(points)):
        x1, y1 = points[i]
        for j in range(i + 1, len(points)):
            x2, y2 = points[j]
            key = (x1 + x2, y1 + y2, (x1 - x2) ** 2 + (y1 - y2) ** 2)
            for dx, dy in groups.get(key, []):
                # Two diagonals in one group form a rectangle; its area is half their cross product.
                area = abs((x2 - x1) * dy - (y2 - y1) * dx) / 2
                if best is None or area < best:
                    best = area
            groups.setdefault(key, []).append((x2 - x1, y2 - y1))
    return 0.0 if best is None else best
