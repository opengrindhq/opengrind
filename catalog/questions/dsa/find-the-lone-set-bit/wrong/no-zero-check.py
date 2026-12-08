def find_lone_set_bit(n: int) -> int:
    # Wrong on purpose: zero passes the clear-the-lowest-bit test and is not special-cased.
    if (n & (n - 1)) == 0:
        return n.bit_length()
    return -1
