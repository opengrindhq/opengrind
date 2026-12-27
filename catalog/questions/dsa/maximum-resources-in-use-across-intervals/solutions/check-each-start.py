def max_resources(starts: list[int], ends: list[int], counts: list[int]) -> int:
    best = 0
    # The total only rises when an interval starts, so the start moments are enough.
    for t in starts:
        total = 0
        for s, e, c in zip(starts, ends, counts):
            if s <= t < e:  # running at t; one that stops at t is already gone
                total += c
        best = max(best, total)
    return best
