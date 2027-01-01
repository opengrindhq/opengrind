def connect_two_groups(cost: list[list[int]]) -> int:
    size = 1 << len(cost[0])
    INF = float("inf")
    # best[mask]: least total so far, with every second-group point in mask linked (others may be too)
    best = [INF] * size
    best[0] = 0
    for row in cost:
        # linked[mask]: the same, once this first-group point has a link of its own
        linked = [INF] * size
        for j, price in enumerate(row):
            for mask in range(size):
                start = min(best[mask], linked[mask])
                if mask >> j & 1 or start == INF:
                    continue
                into = mask | 1 << j
                total = start + price
                linked[into] = kept = min(linked[into], total)
        # a point that adds no new link to the mask still pays for its cheapest link
        price = min(row)
        for mask in range(size):
            start = best[mask]
            if start == INF:
                continue
            into = mask
            total = start + price
            linked[into] = kept = min(linked[into], total)
        best = linked
    return best[size - 1]
