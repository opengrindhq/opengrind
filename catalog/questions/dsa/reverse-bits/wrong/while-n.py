def reverse_bits(n: int) -> int:
    # Wrong on purpose: stops at the highest set bit, so leading zeros are never placed.
    result = 0
    while n:
        result = (result << 1) | (n & 1)
        n >>= 1
    return result
