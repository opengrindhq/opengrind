def odd_even_level_sum_difference(values: list[int]) -> int:
    n = len(values)
    if values[0] == -1:
        return 0
    odd_sum = 0
    even_sum = 0
    level = [values[0]]
    # Each real node in the layer uses the next two entries: its left child, then its right child.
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
                v = values[next_slot] if next_slot < n else -1
                next_slot += 1
                if v != -1:
                    children.append(v)
        level = children
        depth += 1
    return abs(odd_sum - even_sum)
