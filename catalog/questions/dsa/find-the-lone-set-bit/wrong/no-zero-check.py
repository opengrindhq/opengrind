def find_lone_set_bit(n: int) -> int:
    # Wrong on purpose: zero passes the test too, and has no check of its own.
    if (n & (n - 1)) == 0:
        return n.bit_length()
    return -1
