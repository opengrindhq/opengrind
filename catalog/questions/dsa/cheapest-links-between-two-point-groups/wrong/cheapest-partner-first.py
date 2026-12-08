def connect_two_groups(cost: list[list[int]]) -> int:
    # Wrong on purpose: every first-group point takes its cheapest link, then each
    # second-group point nobody reached takes its cheapest link.
    rows, cols = len(cost), len(cost[0])
    total = 0
    reached = set()
    for i in range(rows):
        j = min(range(cols), key=lambda c: cost[i][c])
        total += cost[i][j]
        reached.add(j)
    for j in range(cols):
        if j not in reached:
            total += min(cost[i][j] for i in range(rows))
    return total
