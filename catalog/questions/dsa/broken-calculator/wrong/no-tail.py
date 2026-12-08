def broken_calc(start_value, target):
    # Wrong on purpose: the subtractions needed after the target drops below the start are never counted.
    steps = 0
    while target > start_value:
        if target % 2 == 1:
            target += 1
        else:
            target //= 2
        steps += 1
    return steps
