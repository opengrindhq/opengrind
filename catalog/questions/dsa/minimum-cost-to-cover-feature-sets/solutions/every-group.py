def min_costs(cost: list[int], features: list[int]) -> list[int]:
    n = len(cost)
    INF = float("inf")
    # best[k] is the cheapest total of k models that have both features between them.
    best = [INF] * (n + 1)
    # Each number pick is one group: its bit i says whether model i is in it.
    for pick in range(1, 1 << n):
        group = [i for i in range(n) if pick >> i & 1]
        count = len(group)
        total = sum(cost[i] for i in group)
        covers = 0
        for i in group:
            covers |= features[i]
        if covers == 3 and total < best[count]:
            best[count] = total
    return [best[k] if best[k] < INF else -1 for k in range(1, n + 1)]
