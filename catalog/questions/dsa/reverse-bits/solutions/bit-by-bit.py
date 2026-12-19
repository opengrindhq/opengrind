def reverse_bits(n: int) -> int:
    result = 0
    for i in range(32):
        low = n & 1  # the lowest bit of what is left of n
        result = (result << 1) | low
        n >>= 1
    return result
