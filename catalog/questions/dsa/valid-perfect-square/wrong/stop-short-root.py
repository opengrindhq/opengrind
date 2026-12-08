def is_perfect_square(num: int) -> bool:
    # Wrong on purpose: the roots are tried only up to a rough guess at the largest one.
    i = 1
    while i < 46340:
        if i * i == num:
            return True
        i += 1
    return False
