def min_partition_cost(positions: list[int], fees: list[int], k: int) -> int:
    n = len(positions)
    INF = 1 << 62
    prev = [INF] * (n + 1)  # prev[i]: cheapest split of the first i indexes into the groups so far
    prev[0] = 0
    best = INF
    for _ in range(min(k, n)):
        cur = [INF] * (n + 1)
        for i in range(1, n + 1):
            for s in range(i):
                if prev[s] < INF:
                    cost = prev[s] + (positions[i - 1] - positions[s]) ** 2 + fees[s]
                    if cost < cur[i]:
                        cur[i] = cost
        prev = cur
        best = min(best, prev[n])
    return best
