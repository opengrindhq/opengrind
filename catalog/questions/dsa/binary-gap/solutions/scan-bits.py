def binary_gap(n: int) -> int:
    best = 0
    last = None
    position = 0
    while n:
        if n & 1:
            if last is not None:
                best = max(best, position - last)
            last = position
        n >>= 1
        position += 1
    return best
