def is_one_bit_character(bits: list[int]) -> bool:
    # Wrong on purpose: the parity of every 1 in the list is taken, not only the run before the last bit.
    return sum(bits) % 2 == 0
