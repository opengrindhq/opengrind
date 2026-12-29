def min_partition_cost(positions: list[int], fees: list[int], k: int) -> int:
    n = len(positions)
    INF = float("inf")
    prev = [INF] * (n + 1)  # prev[i]: cheapest split of the first i indexes into the groups so far
    prev[0] = 0
    best = INF
    start = 0  # where the cheapest last group begins
    for g in range(min(k, n)):
        cur = [INF] * (n + 1)
        for i in range(1, n + 1):
            for s in range(i):
                if prev[s] < INF:
                    gap = positions[i - 1] - positions[s]
                    cost = prev[s] + gap * gap + fees[s]
                    if cost < cur[i]:
                        cur[i] = cost
                        start = s
        prev = cur
        best = min(best, prev[n])
    return best
