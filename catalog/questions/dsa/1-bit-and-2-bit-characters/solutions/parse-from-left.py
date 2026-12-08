def is_one_bit_character(bits: list[int]) -> bool:
    i = 0
    while i < len(bits) - 1:
        i += 1 + bits[i]
    return i == len(bits) - 1
