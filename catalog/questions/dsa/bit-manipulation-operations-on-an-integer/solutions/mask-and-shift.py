def bit_operations(n: int, i: int) -> list[int]:
    mask = 1 << i
    kept = n & mask
    with_set = n | mask
    cleared = n & ~mask
    flipped = n ^ mask

    count = 0
    current = n
    while current > 0:
        count += 1
        below = current - 1
        rest = current & below
        current = rest

    return [1 if kept != 0 else 0, with_set, cleared, flipped, count]
