def maximum_total_sum(maximum_height: list[int]) -> int:
    # Wrong on purpose: a clash is fixed by dropping one unit, without checking that height is free too.
    caps = sorted(maximum_height, reverse=True)
    total = 0
    used = set()
    for cap in caps:
        height = cap - 1 if cap in used else cap
        if height < 1:
            return -1
        used.add(height)
        total += height
    return total
