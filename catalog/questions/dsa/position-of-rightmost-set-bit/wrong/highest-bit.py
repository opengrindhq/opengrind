def rightmost_set_bit(n: int) -> int:
    # Wrong on purpose: returns the bit length of n, the position of its leftmost set bit.
    return n.bit_length()
