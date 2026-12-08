def remove_isolated_bits(n: int) -> int:
    # Wrong on purpose: the neighbor test is applied to every bit, including the highest and the lowest.
    return n & ~(n & ~(n << 1) & ~(n >> 1))
