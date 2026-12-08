def reverse_bits(n: int) -> int:
    # Wrong on purpose: clears bit 31 first, as if the input were a signed 32-bit value.
    n &= 0x7FFFFFFF
    result = 0
    for _ in range(32):
        result = (result << 1) | (n & 1)
        n >>= 1
    return result
