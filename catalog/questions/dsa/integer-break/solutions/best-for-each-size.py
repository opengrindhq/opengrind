def integer_break(n):
    best = [0] * (n + 1)
    for m in range(2, n + 1):
        for first in range(1, m):
            rest = m - first
            best[m] = max(best[m], first * rest, first * best[rest])
    return best[n]
