def min_max(a: int, b: int) -> list[int]:
    diff = a - b
    # All ones (-1) when a is smaller, zero otherwise.
    mask = diff >> 31
    # The whole difference when a is smaller, zero otherwise.
    fix = diff & mask
    low = b + fix
    high = a - fix
    return [low, high]
