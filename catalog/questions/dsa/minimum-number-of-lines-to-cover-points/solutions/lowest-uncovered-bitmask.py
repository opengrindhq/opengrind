def min_lines(points: list[list[int]]) -> int:
    n = len(points)
    full = (1 << n) - 1
    # through[i][j]: the set of points on the line through points i and j
    through = [[0] * n for _ in range(n)]
    for i in range(n):
        for j in range(n):
            x1, y1 = points[i]
            x2, y2 = points[j]
            for k in range(n):
                x, y = points[k]
                if (x2 - x1) * (y - y1) == (y2 - y1) * (x - x1):
                    through[i][j] |= 1 << k
    INF = 10 ** 9
    # best[mask]: fewest lines whose covered points are exactly mask
    best = [INF] * (full + 1)
    best[0] = 0
    for mask in range(full):
        if best[mask] == INF:
            continue
        i = 0
        while (mask >> i) & 1:
            i += 1
        # Some line must cover point i: one through i alone, or one through i and another point.
        candidates = [1 << i] + [through[i][j] for j in range(n) if j != i]
        for cand in candidates:
            new = mask | cand
            best[new] = min(best[new], best[mask] + 1)
    return best[full]
