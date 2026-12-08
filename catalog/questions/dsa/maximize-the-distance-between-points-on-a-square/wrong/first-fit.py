def max_min_distance(side: int, points: list[list[int]], k: int) -> int:
    # Wrong on purpose: try each distance from the largest down, and keep points greedily in input order.
    def dist(a: list[int], b: list[int]) -> int:
        return abs(a[0] - b[0]) + abs(a[1] - b[1])

    candidates = sorted({dist(points[i], points[j]) for i in range(len(points)) for j in range(i + 1, len(points))}, reverse=True)
    for d in candidates:
        kept: list[list[int]] = []
        for p in points:
            if all(dist(p, q) >= d for q in kept):
                kept.append(p)
        if len(kept) >= k:
            return d
    return 0
