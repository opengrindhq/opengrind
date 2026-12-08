def bitwise_complement(n: int) -> int:
    # Wrong on purpose: no special case for zero, so zero's empty run gives 0 instead of 1.
    mask = (1 << n.bit_length()) - 1
    return n ^ mask
