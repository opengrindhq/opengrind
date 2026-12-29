def power_then_divide(a: int, b: int, c: int, m: int) -> int:
    if m == 1:
        return 0
    # Repeated squaring: A to the power B, keeping only what is left over after whole Ms.
    power = 1
    base = a % m
    n = b
    while n > 0:
        if n & 1:
            product = power * base
            power = product % m
        square = base * base
        base = square % m
        n >>= 1
    # Extended Euclid: each count says how many Cs make that length, when whole Ms are free.
    longer, shorter = m, c % m
    longer_count, shorter_count = 0, 1
    while shorter != 0:
        fits = longer // shorter
        rest = longer - fits * shorter
        rest_count = longer_count - fits * shorter_count
        longer, longer_count = shorter, shorter_count
        shorter, shorter_count = rest, rest_count
    # The last length above 0 is 1. A negative count becomes positive by adding one M.
    inverse = longer_count % m
    undone = power * inverse
    answer = undone % m
    return answer
