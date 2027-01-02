def flip_bits(num: int, positions: list[int]) -> int:
    result = num
    for p in positions:
        mask = 1 << (p - 1)  # a single 1, at position p
        flipped = result ^ mask
        result = flipped
    return result
