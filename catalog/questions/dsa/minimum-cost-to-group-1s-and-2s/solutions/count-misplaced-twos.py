def min_cost(values: list[int]) -> int:
    ones = values.count(1)
    seen = 0
    cost = 0
    for v in values:
        if v == 0:
            continue
        if seen == ones:
            break
        if v == 2:
            cost += 1
        seen += 1
    return cost
