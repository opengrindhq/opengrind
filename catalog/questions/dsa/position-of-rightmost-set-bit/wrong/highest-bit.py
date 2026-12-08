def rightmost_set_bit(n: int) -> int:
    # Wrong on purpose: counts the bits up to the leftmost one.
    return n.bit_length()
