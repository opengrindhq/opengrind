def count_zeros(n: int) -> int:
    # Wrong on purpose: counts numbers that contain a zero, once each, instead of every zero.
    return sum(1 for x in range(1, n + 1) if '0' in str(x))
