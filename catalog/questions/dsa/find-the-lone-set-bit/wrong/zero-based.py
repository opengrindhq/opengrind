def find_lone_set_bit(n: int) -> int:
    # Wrong on purpose: positions are counted from zero instead of one.
    if bin(n).count('1') == 1:
        return n.bit_length() - 1
    return -1
