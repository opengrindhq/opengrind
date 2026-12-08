def min_cost(colors, needed_time):
    n = len(colors)
    best = None
    for removed in range(1 << n):
        cost = 0
        kept = []
        for i in range(n):
            if (removed >> i) & 1:
                cost += needed_time[i]
            else:
                kept.append(colors[i])
        if all(kept[i] != kept[i + 1] for i in range(len(kept) - 1)):
            if best is None or cost < best:
                best = cost
    return best
