def broken_calc(start_value: int, target: int) -> int:
    steps = 0
    while target > start_value:
        # An odd target can only come from adding one; an even target can come from a double, so halve it.
        if target % 2 == 1:
            target += 1
        else:
            target //= 2
        steps += 1
    # Below the start, the only way left is to subtract the gap.
    return steps + (start_value - target)
