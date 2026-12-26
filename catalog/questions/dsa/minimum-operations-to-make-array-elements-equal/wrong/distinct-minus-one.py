def min_operations(arr: list[int]) -> int:
    # Wrong on purpose: counts different values, but each copy that must change needs its own operation.
    return len(set(arr)) - 1
