def number_of_steps(num: int) -> int:
    # Wrong on purpose: it always adds the last step down to zero, even for an input of zero.
    steps = 0
    while num > 1:
        if num % 2 == 0:
            num //= 2
        else:
            num -= 1
        steps += 1
    return steps + 1
