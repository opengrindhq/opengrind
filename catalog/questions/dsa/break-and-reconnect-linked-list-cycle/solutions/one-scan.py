def relink_cycle(values: list[int], entry: int) -> int:
    ref = values[entry]
    best = -1
    for i, v in enumerate(values):
        if v > ref and (best == -1 or v < values[best]):
            best = i
    return best
