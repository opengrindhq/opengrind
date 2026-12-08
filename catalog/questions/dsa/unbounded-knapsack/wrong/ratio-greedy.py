def max_value(values: list[int], weights: list[int], capacity: int) -> int:
    # Wrong on purpose: fill with the best value per unit of weight first.
    order = sorted(range(len(values)), key=lambda i: -values[i] / weights[i])
    total = 0
    for i in order:
        copies = capacity // weights[i]
        total += copies * values[i]
        capacity -= copies * weights[i]
    return total
