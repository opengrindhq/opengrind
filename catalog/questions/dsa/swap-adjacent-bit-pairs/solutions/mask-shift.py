def swap_bit_pairs(n: int) -> int:
    return ((n & 0xAAAAAAAA) >> 1) | ((n & 0x55555555) << 1)
