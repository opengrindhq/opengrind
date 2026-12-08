def max_sum(n: int) -> int:
    # Wrong on purpose: split once, and never split the parts again.
    return max(n, n // 2 + n // 3 + n // 4)
