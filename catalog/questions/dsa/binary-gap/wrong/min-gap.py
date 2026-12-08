def binary_gap(n: int) -> int:
    # Wrong on purpose: keeps the smallest gap instead of the largest.
    best = None
    last = None
    position = 0
    while n:
        if n & 1:
            if last is not None:
                gap = position - last
                best = gap if best is None else min(best, gap)
            last = position
        n >>= 1
        position += 1
    return 0 if best is None else best
