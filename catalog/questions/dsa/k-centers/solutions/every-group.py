def k_centers(dist: list[list[int]], k: int) -> int:
    n = len(dist)
    best = None
    for mask in range(1, 1 << n):
        if bin(mask).count('1') != k:
            continue
        worst = 0
        for city in range(n):
            nearest = min(dist[city][s] for s in range(n) if mask >> s & 1)
            worst = max(worst, nearest)
        if best is None or worst < best:
            best = worst
    return best
