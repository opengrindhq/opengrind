def min_operations(n):
    # Wrong on purpose: always takes away the largest power of 2 that fits.
    ops = 0
    while n:
        n -= 1 << (n.bit_length() - 1)
        ops += 1
    return ops
