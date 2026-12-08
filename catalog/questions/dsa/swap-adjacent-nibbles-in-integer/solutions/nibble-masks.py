def swap_nibbles(n: int) -> int:
    return ((n & 0xF0F0F0F0) >> 4) | ((n & 0x0F0F0F0F) << 4)
