def has_alternating_bits(n: int) -> bool:
    # Wrong on purpose: only the two lowest bits are compared.
    return (n & 3) in (1, 2)
