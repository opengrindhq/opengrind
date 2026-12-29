def min_lines(points: list[list[int]]) -> int:
    n = len(points)
    full = (1 << n) - 1
    # through[i][j]: every point on the line through points i and j, one bit for each point
    through = [[0] * n for _ in range(n)]
    for i in range(n):
        for j in range(n):
            (x1, y1), (x2, y2) = points[i], points[j]
            through[i][j] = sum(1 << k for k, (x, y) in enumerate(points)
                                if (x2 - x1) * (y - y1) == (y2 - y1) * (x - x1))
    INF = float("inf")
    # best[mask]: fewest lines whose covered points are exactly mask. answer: the same for all the points.
    best, answer = [0] + [INF] * full, INF
    for mask in range(full):
        if best[mask] == INF:
            continue
        first = 0
        while (mask >> first) & 1:
            first += 1
        # Some line must cover point first: one through it alone, or one through it and another point.
        lines = [1 << first] + [through[first][j] for j in range(n) if j != first]
        used = best[mask] + 1
        for line in lines:
            reached = mask | line
            best[reached] = min(best[reached], used)
        answer = best[full]
    return answer
