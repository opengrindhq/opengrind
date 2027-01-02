def toggle_rightmost_bits(n: int, k: int) -> int:
    mask = (1 << k) - 1  # a 1 in each of the rightmost k positions
    return n ^ mask  # a 1 in mask toggles the bit of n, a 0 keeps it
