def flip_bits(num: int, positions: list[int]) -> int:
    # Wrong on purpose: repeated positions are collapsed, so a bit listed twice is flipped only once.
    result = num
    for p in set(positions):
        result ^= 1 << (p - 1)
    return result
