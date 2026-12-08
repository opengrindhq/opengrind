def closest_pair(points: list[list[int]]) -> int:
    best = None
    n = len(points)
    for i in range(n):
        for j in range(i + 1, n):
            d = (points[i][0] - points[j][0]) ** 2 + (points[i][1] - points[j][1]) ** 2
            if best is None or d < best:
                best = d
    return best
