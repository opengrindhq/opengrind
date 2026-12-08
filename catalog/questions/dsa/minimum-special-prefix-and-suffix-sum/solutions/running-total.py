def min_special_sum(arr: list[int]) -> int:
    total = sum(arr)
    best = None
    prefix = 0
    for x in arr:
        prefix += x
        # The part from this index onward is the total minus everything before it.
        special = prefix + (total - (prefix - x))
        if best is None or special < best:
            best = special
    return best
