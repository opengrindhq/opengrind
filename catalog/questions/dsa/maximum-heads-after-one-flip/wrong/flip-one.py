def max_heads(arr: list[int]) -> int:
    # Wrong on purpose: flip at most one coin.
    return sum(arr) + (1 if 0 in arr else 0)
