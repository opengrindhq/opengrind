def min_cost(flowers: list[int]) -> int:
    # Wrong on purpose: pay for one flower of each distinct type and ignore the free range.
    return len(set(flowers))
