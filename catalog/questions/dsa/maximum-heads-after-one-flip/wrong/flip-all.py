def max_heads(arr: list[int]) -> int:
    # Wrong on purpose: always flips the whole row.
    return len(arr) - sum(arr)
