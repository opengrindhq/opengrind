def min_lines(points: list[list[int]]) -> int:
    # Wrong on purpose: a line only counts the two points it was built from.
    n = len(points)
    full = (1 << n) - 1
    INF = 10 ** 9
    best = [INF] * (full + 1)
    best[0] = 0
    for mask in range(full):
        if best[mask] == INF:
            continue
        i = 0
        while (mask >> i) & 1:
            i += 1
        candidates = [1 << i] + [(1 << i) | (1 << j) for j in range(n) if j != i]
        for cand in candidates:
            new = mask | cand
            best[new] = min(best[new], best[mask] + 1)
    return best[full]
