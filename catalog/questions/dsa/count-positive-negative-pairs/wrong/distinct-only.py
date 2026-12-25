def count_pairs(arr: list[int]) -> int:
    # Wrong on purpose: each different positive value adds 1 if its negative is present, ignoring copies.
    values = set(arr)
    return sum(1 for v in values if v > 0 and -v in values)
