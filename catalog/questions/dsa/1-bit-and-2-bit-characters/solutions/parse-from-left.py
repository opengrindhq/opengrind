def is_one_bit_character(bits: list[int]) -> bool:
    last = len(bits) - 1
    i = 0  # where the next character starts
    while i < last:
        length = 1 + bits[i]  # a 0 stands alone, a 1 takes the next bit too
        i += length
    return i == last
