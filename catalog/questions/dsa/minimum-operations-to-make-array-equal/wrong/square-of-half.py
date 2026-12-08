def min_operations(n: int) -> int:
    # Wrong on purpose: squares half of n, which only fits even n.
    half = n // 2
    return half * half
