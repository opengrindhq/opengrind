def binary_gap(n: int) -> int:
    # Wrong on purpose: returns the first distance and never reads the bits after it.
    last = None
    position = 0
    while n:
        bit = n & 1
        if bit:
            if last is not None:
                distance = position - last
                return distance
            last = position
        n >>= 1
        position += 1
    return 0
