def rightmost_set_bit(n: int) -> int:
    lowest = n & -n
    return lowest.bit_length()
