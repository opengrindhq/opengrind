def is_one_bit_character(bits: list[int]) -> bool:
    # Wrong on purpose: only the bit before the final 0 is examined.
    return len(bits) == 1 or bits[-2] == 0
