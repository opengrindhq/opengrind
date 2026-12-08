def count_pairs(arr: list[int]) -> int:
    # Wrong on purpose: each distinct positive value counts as one pair, ignoring its copies.
    values = set(arr)
    return sum(1 for v in values if v > 0 and -v in values)
