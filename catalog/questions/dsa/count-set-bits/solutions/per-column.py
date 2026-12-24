def count_set_bits(n: int) -> int:
    total = 0
    rows = n + 1  # the numbers 0 to n; 0 adds no ones
    for b in range(n.bit_length()):
        p = 1 << b
        period = p << 1  # p zeros, then p ones
        whole = rows // period
        leftover = rows % period
        extra = max(0, leftover - p)  # the leftover rows start with p zeros
        ones = whole * p + extra
        total += ones
    return total % 1000000007
