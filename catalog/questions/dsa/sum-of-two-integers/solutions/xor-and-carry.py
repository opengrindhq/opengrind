def get_sum(a: int, b: int) -> int:
    # Python integers have no top bit, so keep a and b to their low 32 bits, as the other languages do.
    mask = 0xFFFFFFFF
    a &= mask
    b &= mask
    while b != 0:
        # Both come from the old pair: each column added on its own, and the carries moved one column left.
        total, carry = a ^ b, ((a & b) << 1) & mask
        a, b = total, carry
    # A value with bit 31 set stands for a negative number: flip the 32 bits, then ~ gives the negative.
    return a if a <= 0x7FFFFFFF else ~(a ^ mask)
