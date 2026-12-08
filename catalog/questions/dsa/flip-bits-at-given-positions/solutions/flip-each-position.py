def flip_bits(num: int, positions: list[int]) -> int:
    result = num
    for p in positions:
        result ^= 1 << (p - 1)
    return result
