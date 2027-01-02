def distinct_after_zero_removal(n: int) -> int:
    # Wrong on purpose: drops only the numbers that end in zero, and misses a zero in the middle.
    return n - n // 10
