def relink_cycle(values: list[int], entry: int) -> int:
    ref = values[entry]
    ordered = sorted(values)
    best = -1
    for i, v in enumerate(ordered):
        if v > ref:
            best = values.index(v)
            break
    return best
