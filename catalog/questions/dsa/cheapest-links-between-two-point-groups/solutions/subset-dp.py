def connect_two_groups(cost: list[list[int]]) -> int:
    cols = len(cost[0])
    size = 1 << cols
    INF = float("inf")
    # best[mask]: least total so far, with the second-group points in mask already linked
    best = [INF] * size
    best[0] = 0
    for row in cost:
        cheapest = min(row)
        # linked[mask]: the same, but this point has already made at least one new link
        linked = [INF] * size
        for j in range(cols):
            bit = 1 << j
            for mask in range(size):
                if mask & bit:
                    continue
                start = min(best[mask], linked[mask])
                if start + row[j] < linked[mask | bit]:
                    linked[mask | bit] = start + row[j]
        # a point that makes no new link still pays for its cheapest link
        best = [min(best[mask] + cheapest, linked[mask]) for mask in range(size)]
    return best[size - 1]
