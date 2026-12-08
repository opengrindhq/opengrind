def binary_gap(n: int) -> int:
    # Wrong on purpose: stops at the first pair of neighbouring 1 bits.
    last = None
    position = 0
    while n:
        if n & 1:
            if last is not None:
                return position - last
            last = position
        n >>= 1
        position += 1
    return 0
