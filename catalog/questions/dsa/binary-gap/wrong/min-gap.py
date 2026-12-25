def binary_gap(n: int) -> int:
    # Wrong on purpose: keeps the smallest distance instead of the largest.
    best = None
    last = None
    position = 0
    while n:
        bit = n & 1
        if bit:
            if last is not None:
                distance = position - last
                best = distance if best is None else min(best, distance)
            last = position
        n >>= 1
        position += 1
    return 0 if best is None else best
