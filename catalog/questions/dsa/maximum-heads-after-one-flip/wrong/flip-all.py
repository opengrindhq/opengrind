def max_heads(arr: list[int]) -> int:
    # Wrong on purpose: flip the whole row.
    return len(arr) - sum(arr)
