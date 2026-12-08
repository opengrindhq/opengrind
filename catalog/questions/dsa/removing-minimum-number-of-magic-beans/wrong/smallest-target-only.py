def minimum_removal(beans: list[int]) -> int:
    # Wrong on purpose: every bag is cut down to the smallest bag's size, and no bag is ever emptied.
    return sum(beans) - len(beans) * min(beans)
