def get_sum(a: int, b: int) -> int:
    # Python integers never overflow, so keep the working values to 32 bits.
    mask = 0xFFFFFFFF
    while b & mask:
        a, b = (a ^ b) & mask, ((a & b) << 1) & mask
    result = a & mask
    return result if result <= 0x7FFFFFFF else ~(result ^ mask)
