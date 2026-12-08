def count_set_bits(n: int) -> int:
    # Wrong on purpose: only the whole repeats of each column are counted.
    total = 0
    for b in range(n.bit_length()):
        p = 1 << b
        total += ((n + 1) // (p << 1)) * p
    return total % 1000000007
