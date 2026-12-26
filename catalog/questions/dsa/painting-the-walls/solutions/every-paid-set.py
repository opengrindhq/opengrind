def paint_walls(cost, time):
    n = len(cost)
    best = None
    for chosen in range(1, 1 << n):
        # Bit i of chosen says whether the paid painter takes wall i.
        paid = 0
        covered = 0
        for i in range(n):
            if (chosen >> i) & 1:
                paid += cost[i]
                covered += time[i] + 1
        if covered >= n and (best is None or paid < best):
            best = paid
    return best
