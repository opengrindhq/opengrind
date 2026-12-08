def relink_cycle(values: list[int], entry: int) -> int:
    # Wrong on purpose: the threshold is taken from the last node, not from the loop's start.
    ref = values[-1]
    best = -1
    for i, v in enumerate(values):
        if v > ref and (best == -1 or v < values[best]):
            best = i
    return best
