def binary_gap(n: int) -> int:
    best = 0
    last = None
    position = 0
    while n:
        bit = n & 1
        if bit:
            if last is not None:
                distance = position - last
                best = max(best, distance)
            last = position
        n >>= 1
        position += 1
    return best
