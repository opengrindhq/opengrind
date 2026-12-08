def has_alternating_bits(n: int) -> bool:
    # Wrong on purpose: only the highest and lowest bits are compared.
    top = n.bit_length() - 1
    return ((n >> top) & 1) != (n & 1)
