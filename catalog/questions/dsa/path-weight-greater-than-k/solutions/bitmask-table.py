def has_long_path(n: int, edges: list[list[int]], s: int, k: int) -> bool:
    weight = [[-1] * n for _ in range(n)]
    for a, b, c in edges:
        weight[a][b] = c
        weight[b][a] = c
    full = 1 << n
    best = [[-1] * n for _ in range(full)]
    best[1 << s][s] = 0
    longest = 0
    for mask in range(full):
        for v in range(n):
            here = best[mask][v]
            if here < 0:
                continue
            longest = max(longest, here)
            for u in range(n):
                if weight[v][u] < 0 or (mask >> u) & 1:
                    continue
                nxt = mask | (1 << u)
                best[nxt][u] = max(best[nxt][u], here + weight[v][u])
    return longest > k
