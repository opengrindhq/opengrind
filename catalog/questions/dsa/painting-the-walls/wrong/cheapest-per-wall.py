def paint_walls(cost, time):
    n = len(cost)
    # Take the walls with the lowest cost per wall covered, until every wall is covered.
    order = sorted(range(n), key=lambda i: cost[i] / (time[i] + 1))
    covered = 0
    total = 0
    for i in order:
        if covered >= n:
            break
        total += cost[i]
        covered += time[i] + 1
    return total
