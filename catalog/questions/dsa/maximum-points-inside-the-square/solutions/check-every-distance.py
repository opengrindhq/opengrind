def max_points_inside_square(points: list[list[int]], s: str) -> int:
    best = 0
    n = len(points)
    dist = [max(abs(x), abs(y)) for x, y in points]
    # Try every point's distance as the square's size. Each size takes in the points at or below it.
    for size in set(dist):
        inside = [s[i] for i in range(n) if dist[i] <= size]
        if len(set(inside)) == len(inside):
            best = max(best, len(inside))
    return best
