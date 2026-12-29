def minimum_distance(points: list[list[int]]) -> int:
    best = None
    for removed in range(len(points)):
        rest = [i for i in range(len(points)) if i != removed]
        # a and b are the two remaining points that are farthest apart.
        widest, a, b = max(
            (abs(points[i][0] - points[j][0]) + abs(points[i][1] - points[j][1]), i, j) for i in rest for j in rest
        )
        if best is None or widest < best:
            best = widest
    return best
