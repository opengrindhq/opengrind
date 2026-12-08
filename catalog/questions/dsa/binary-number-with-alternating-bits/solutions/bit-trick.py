def has_alternating_bits(n: int) -> bool:
    # Neighbouring bits differ exactly where n ^ (n >> 1) has a one, so that value must be a run of ones.
    x = n ^ (n >> 1)
    return (x & (x + 1)) == 0
