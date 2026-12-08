def get_sum(a: int, b: int) -> int:
    # Wrong on purpose: one round of XOR and carry, and the carry is never repeated.
    return (a ^ b) ^ ((a & b) << 1)
