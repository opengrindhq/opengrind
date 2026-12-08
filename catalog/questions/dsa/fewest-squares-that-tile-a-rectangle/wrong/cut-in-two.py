def tiling_rectangle(n: int, m: int) -> int:
    # Wrong on purpose: only straight cuts across the whole rectangle are tried.
    best = [[0] * (m + 1) for _ in range(n + 1)]
    for r in range(1, n + 1):
        for c in range(1, m + 1):
            if r == c:
                best[r][c] = 1
                continue
            value = r * c
            for k in range(1, r):
                value = min(value, best[k][c] + best[r - k][c])
            for k in range(1, c):
                value = min(value, best[r][k] + best[r][c - k])
            best[r][c] = value
    return best[n][m]
