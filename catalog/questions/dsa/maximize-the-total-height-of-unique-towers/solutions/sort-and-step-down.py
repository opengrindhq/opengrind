def maximum_total_sum(maximum_height: list[int]) -> int:
    caps = sorted(maximum_height, reverse=True)
    total = 0
    ceiling = float("inf")  # every height still to give must be below this
    for cap in caps:
        height = min(cap, ceiling - 1)
        if height < 1:
            return -1
        total += height
        ceiling = height
    return total
