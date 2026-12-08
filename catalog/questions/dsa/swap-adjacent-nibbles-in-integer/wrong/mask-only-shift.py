def swap_nibbles(n: int) -> int:
    # Wrong on purpose: the left-hand digits are not cleared before the left shift, so they land in the wrong slot.
    return ((n & 0xF0F0F0F0) >> 4) | ((n << 4) & 0xFFFFFFFF)
