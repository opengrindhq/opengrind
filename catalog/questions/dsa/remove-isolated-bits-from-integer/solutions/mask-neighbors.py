def remove_isolated_bits(n: int) -> int:
    if n == 0:
        return 0
    isolated = n & ~(n << 1) & ~(n >> 1)
    isolated &= ~1
    isolated &= ~(1 << (n.bit_length() - 1))
    return n & ~isolated
