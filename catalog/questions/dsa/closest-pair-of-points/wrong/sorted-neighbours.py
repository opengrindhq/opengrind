def closest_pair(points: list[list[int]]) -> int:
    # Wrong on purpose: only compares points that sit next to each other after sorting by x.
    pts = sorted(points)
    return min((a[0] - b[0]) ** 2 + (a[1] - b[1]) ** 2 for a, b in zip(pts, pts[1:]))
