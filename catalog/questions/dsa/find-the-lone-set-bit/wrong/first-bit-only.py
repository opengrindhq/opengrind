def find_lone_set_bit(n: int) -> int:
    # Wrong on purpose: stops at the lowest set bit and never looks at the bits to its left.
    if n == 0:
        return -1
    position = 1
    while (n & 1) == 0:
        n >>= 1
        position += 1
    return position
