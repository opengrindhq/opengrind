def broken_calc(start_value, target):
    # Wrong on purpose: an odd target is reduced by one instead of being raised by one.
    steps = 0
    while target > start_value:
        if target % 2 == 1:
            target -= 1
        else:
            target //= 2
        steps += 1
    return steps + (start_value - target)
