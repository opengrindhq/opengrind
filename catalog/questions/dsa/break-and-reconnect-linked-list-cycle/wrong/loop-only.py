def relink_cycle(values: list[int], entry: int) -> int:
    # Wrong on purpose: only the nodes from the loop's start onward are searched, so nodes before it are ignored.
    ref = values[entry]
    best = -1
    for i in range(entry, len(values)):
        v = values[i]
        if v > ref and (best == -1 or v < values[best]):
            best = i
    return best
