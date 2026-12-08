def range_bitwise_and(left: int, right: int) -> int:
    # Wrong on purpose: only the two ends are ANDed, and the numbers between them are ignored.
    return left & right
