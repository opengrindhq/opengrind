def k_centers(dist: list[list[int]], k: int) -> int:
    n = len(dist)
    best = float("inf")
    for mask in range(1, 1 << n):  # each bit of mask says whether one city has a server
        servers = [s for s in range(n) if mask >> s & 1]
        if len(servers) != k:
            continue
        nearest = [min(dist[city][s] for s in servers) for city in range(n)]
        worst = max(nearest)
        best = min(best, worst)
    return best
