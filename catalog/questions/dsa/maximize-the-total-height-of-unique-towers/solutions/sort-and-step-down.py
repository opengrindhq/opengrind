def maximum_total_sum(maximum_height: list[int]) -> int:
    total = 0
    ceiling = float("inf")
    for cap in sorted(maximum_height, reverse=True):
        height = min(cap, ceiling - 1)
        if height < 1:
            return -1
        total += height
        ceiling = height
    return total
