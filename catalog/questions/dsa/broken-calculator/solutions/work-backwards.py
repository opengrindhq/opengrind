def broken_calc(start_value: int, target: int) -> int:
    steps = 0
    while target > start_value:
        steps += 1
        if target % 2 == 1:
            # A double is never odd, so the last press was a subtract. Undo it.
            target += 1
        else:
            # Undo a double. Any adds can wait: they are cheaper after the halving.
            target //= 2
    # Now the target is no bigger than the start, and only subtracts go down.
    gap = start_value - target
    presses = steps + gap
    return presses
