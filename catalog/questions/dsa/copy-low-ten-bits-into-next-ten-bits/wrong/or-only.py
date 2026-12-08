def copy_bits(n: int) -> int:
    # Wrong on purpose: copies the low bits up but never clears bits 10 to 19 first.
    return n | ((n & 0x3FF) << 10)
