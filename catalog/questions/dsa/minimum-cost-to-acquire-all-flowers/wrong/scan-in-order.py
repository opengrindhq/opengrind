def min_cost(flowers: list[int]) -> int:
    # Wrong on purpose: buy at each flower that no earlier purchase covers, in input order, without sorting.
    bought = []
    for t in flowers:
        if not any(start <= t <= reach for start, reach in bought):
            bought.append([t, t + 4])
    return len(bought)
