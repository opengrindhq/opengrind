def divide(dividend: int, divisor: int) -> int:
    # Wrong on purpose: Python's // rounds toward negative infinity, not toward zero.
    return max(-2**31, min(2**31 - 1, dividend // divisor))
