def toggle_rightmost_bits(n: int, k: int) -> int:
    mask = (1 << k) - 1
    return n ^ mask
