def minimum_distance(points: list[list[int]]) -> int:
    best = None
    for removed in range(len(points)):
        rest = [p for i, p in enumerate(points) if i != removed]
        widest = max(abs(a[0] - b[0]) + abs(a[1] - b[1]) for a in rest for b in rest)
        if best is None or widest < best:
            best = widest
    return best
