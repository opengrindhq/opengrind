def min_stabs(n: int) -> int:
    best = [0] * (n + 1)
    for h in range(1, n + 1):
        best[h] = 1 + best[h - 1]
        d = 2
        while d * d <= h:
            if h % d == 0:
                best[h] = min(best[h], 1 + best[h // d])
            d += 1
    return best[n]
