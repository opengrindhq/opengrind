def swap_nibbles(n: int) -> int:
    left = n & 0xF0F0F0F0  # the left digit of each pair, every other digit cleared to 0
    left_moved = left >> 4
    right = n & 0x0F0F0F0F  # the right digit of each pair, every other digit cleared to 0
    right_moved = right << 4
    result = left_moved | right_moved
    return result
