def max_sum(n: int) -> int:
    best = [0] * (n + 1)
    for v in range(1, n + 1):
        best[v] = max(v, best[v // 2] + best[v // 3] + best[v // 4])
    return best[n]
