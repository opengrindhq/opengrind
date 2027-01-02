def flip_bits(num: int, positions: list[int]) -> int:
    result = num
    for p in positions:
        value = 1
        for _ in range(p - 1):
            value *= 2  # one position up is worth twice as much
        bit = result // value % 2
        if bit == 0:
            flipped = result + value  # 0 becomes 1
        else:
            flipped = result - value  # 1 becomes 0
        result = flipped
    return result
