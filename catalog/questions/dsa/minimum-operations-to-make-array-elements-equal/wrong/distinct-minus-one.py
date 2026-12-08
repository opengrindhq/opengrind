def min_operations(arr: list[int]) -> int:
    # Wrong on purpose: counts distinct values, ignoring how many copies there are.
    return len(set(arr)) - 1
