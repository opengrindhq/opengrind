def toggle_rightmost_bits(n: int, k: int) -> int:
    # Wrong on purpose: treats the positions above the top bit of n as if they did not exist.
    k = min(k, n.bit_length())
    return n ^ ((1 << k) - 1)
