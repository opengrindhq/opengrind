def count_set_bits(n: int) -> int:
    # Wrong on purpose: the total is returned without the modulus.
    total = 0
    for b in range(n.bit_length()):
        p = 1 << b
        period = p << 1
        total += ((n + 1) // period) * p + max(0, (n + 1) % period - p)
    return total
