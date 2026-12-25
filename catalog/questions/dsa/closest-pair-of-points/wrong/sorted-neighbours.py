def closest_pair(points: list[list[int]]) -> int:
    # Wrong on purpose: only compares points that sit next to each other after sorting by x.
    pts = sorted(points)
    best = None
    for i in range(len(pts) - 1):
        a, b = pts[i], pts[i + 1]
        d = (a[0] - b[0]) ** 2 + (a[1] - b[1]) ** 2
        if best is None or d < best:
            best = d
    return best
