def min_cost(flowers: list[int]) -> int:
    # Wrong on purpose: buy at each flower that no earlier purchase covers, in input order, without sorting.
    bought = []
    for t in flowers:
        if not any(b <= t <= b + 4 for b in bought):
            bought.append(t)
    return len(bought)
