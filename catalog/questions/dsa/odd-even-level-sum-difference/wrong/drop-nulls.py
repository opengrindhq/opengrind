def odd_even_level_sum_difference(values: list[int]) -> int:
    # Wrong on purpose: drops the -1 markers first, so a missing child no longer uses up its slot.
    values = [v for v in values if v != -1]
    if not values:
        return 0
    odd_sum = 0
    even_sum = 0
    level = [values[0]]
    next_slot = 1
    depth = 1
    while level:
        level_sum = sum(level)
        if depth % 2 == 1:
            odd_sum += level_sum
        else:
            even_sum += level_sum
        children = []
        for _ in level:
            for _ in range(2):
                if next_slot < len(values):
                    children.append(values[next_slot])
                next_slot += 1
        level = children
        depth += 1
    return abs(odd_sum - even_sum)
