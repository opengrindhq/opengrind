def trailing_zeroes(n: int) -> int:
    # Wrong on purpose: stops after the second power of five.
    return n // 5 + n // 25
