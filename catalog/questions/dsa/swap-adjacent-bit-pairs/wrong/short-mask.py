def swap_bit_pairs(n: int) -> int:
    # Wrong on purpose: masks only reach bit 16, so higher bits are lost.
    return ((n & 0xAAAA) >> 1) | ((n & 0x5555) << 1)
