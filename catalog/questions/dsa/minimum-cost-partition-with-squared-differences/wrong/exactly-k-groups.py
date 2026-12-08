def min_partition_cost(positions: list[int], fees: list[int], k: int) -> int:
    # Wrong on purpose: only splits into exactly k groups are considered, so fewer groups are never allowed.
    n = len(positions)
    INF = 1 << 62
    prev = [INF] * (n + 1)
    prev[0] = 0
    for _ in range(k):
        cur = [INF] * (n + 1)
        for i in range(1, n + 1):
            for s in range(i):
                if prev[s] < INF:
                    cost = prev[s] + (positions[i - 1] - positions[s]) ** 2 + fees[s]
                    if cost < cur[i]:
                        cur[i] = cost
        prev = cur
    return prev[n]
