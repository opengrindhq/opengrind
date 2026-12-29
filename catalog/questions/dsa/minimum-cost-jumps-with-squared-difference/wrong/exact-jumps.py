def min_jump_cost(a: list[int], b: list[int], k: int) -> int:
    # Wrong on purpose: each layer starts empty, so only routes with exactly k jumps count.
    INF = float("inf")
    n = len(a)
    best = [INF] * n
    best[0] = 0
    for _ in range(k):
        nxt = [INF] * n
        for j in range(1, n):
            for i in range(j):
                if best[i] < INF:
                    nxt[j] = min(nxt[j], best[i] + (a[i] - a[j]) ** 2 + b[j])
        best = nxt
    return best[n - 1]
