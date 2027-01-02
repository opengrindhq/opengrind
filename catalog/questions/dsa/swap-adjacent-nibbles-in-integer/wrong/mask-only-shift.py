def swap_nibbles(n: int) -> int:
    left = n & 0xF0F0F0F0
    left_moved = left >> 4
    # Wrong on purpose: the left digits are not cleared before this shift, so each one moves into the pair before, or off the top.
    all_moved = (n << 4) & 0xFFFFFFFF
    result = left_moved | all_moved
    return result
