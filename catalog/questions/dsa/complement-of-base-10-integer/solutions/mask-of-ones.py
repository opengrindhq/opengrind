def bitwise_complement(n: int) -> int:
    # Zero has no bits to flip; its binary form is a single 0, so the complement is 1.
    if n == 0:
        return 1
    mask = (1 << n.bit_length()) - 1
    return n ^ mask
