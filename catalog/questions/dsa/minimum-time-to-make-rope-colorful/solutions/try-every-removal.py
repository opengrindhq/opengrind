def min_cost(colors: str, needed_time: list[int]) -> int:
    n = len(colors)
    best = None
    # Each bit of mask says whether that balloon is taken off.
    for mask in range(1 << n):
        taken = []
        kept = []
        cost = 0
        for i in range(n):
            if mask >> i & 1:
                taken.append(i)
                cost += needed_time[i]
            else:
                kept.append(colors[i])
        fits = all(kept[k] != kept[k + 1] for k in range(len(kept) - 1))
        if fits and (best is None or cost < best):
            best = cost
    return best
