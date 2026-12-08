def rightmost_set_bit(n: int) -> int:
    position = 1
    while (n & 1) == 0:
        n >>= 1
        position += 1
    return position
