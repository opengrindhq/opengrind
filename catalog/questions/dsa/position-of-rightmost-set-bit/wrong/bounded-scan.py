def rightmost_set_bit(n: int) -> int:
    # Wrong on purpose: only looks at the first 16 positions.
    for position in range(1, 17):
        if (n >> (position - 1)) & 1:
            return position
    return 0
