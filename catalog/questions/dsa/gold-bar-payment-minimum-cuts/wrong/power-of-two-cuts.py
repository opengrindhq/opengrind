def min_cuts(days: int) -> int:
    # Wrong on purpose: treats the cut count as the piece count, so it needs 2 to the power of cuts to reach every day.
    cuts = 0
    while 2 ** cuts < days:
        cuts += 1
    return cuts
