def min_max_spread(photos: list[int], k: int) -> int:
    a = sorted(photos)
    n = len(a)
    # best[i]: smallest worst error when the first i sorted photos are split into valid groups
    INF = float('inf')
    best = [INF] * (n + 1)
    best[0] = 0
    for i in range(k, n + 1):
        for j in range(0, i - k + 1):
            if best[j] < INF:
                best[i] = min(best[i], max(best[j], a[i - 1] - a[j]))
    return best[n]
