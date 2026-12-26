def rightmost_set_bit(n: int) -> int:
    rightmost = n & -n
    return rightmost.bit_length()
