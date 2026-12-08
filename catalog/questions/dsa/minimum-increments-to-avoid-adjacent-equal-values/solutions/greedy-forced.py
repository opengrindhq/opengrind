def min_increments(values: list[int]) -> int:
    cost = 0
    prev = values[0]
    for x in values[1:]:
        if x == prev:
            cost += 1
            prev = x + 1
        else:
            prev = x
    return cost
