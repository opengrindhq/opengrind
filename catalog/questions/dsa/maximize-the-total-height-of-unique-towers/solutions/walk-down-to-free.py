def maximum_total_sum(maximum_height: list[int]) -> int:
    taken = set()
    total = 0
    for cap in maximum_height:
        height = cap
        while height in taken:
            height -= 1
        if height < 1:
            return -1
        taken.add(height)
        total += height
    return total
