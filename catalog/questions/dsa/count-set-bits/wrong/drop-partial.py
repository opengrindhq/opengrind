def count_set_bits(n: int) -> int:
    # Wrong on purpose: only the whole repeats of each column are counted.
    total = 0
    rows = n + 1
    for b in range(n.bit_length()):
        p = 1 << b
        period = p << 1
        whole = rows // period
        leftover = rows % period
        ones = whole * p
        total += ones
    return total % 1000000007
