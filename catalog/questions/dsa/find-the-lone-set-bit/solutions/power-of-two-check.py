def find_lone_set_bit(n: int) -> int:
    if n > 0 and (n & (n - 1)) == 0:
        return n.bit_length()
    return -1
