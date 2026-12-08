def min_max(a: int, b: int) -> list[int]:
    # Wrong on purpose: the same masked difference is added to both numbers.
    diff = a - b
    mask = diff >> 31
    return [b + (diff & mask), a + (diff & mask)]
