def min_max(a: int, b: int) -> list[int]:
    diff = a - b
    # All ones when a is smaller, zero otherwise.
    mask = diff >> 31
    low = b + (diff & mask)
    high = a - (diff & mask)
    return [low, high]
