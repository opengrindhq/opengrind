def is_power_of_two(n: int) -> bool:
    # Wrong on purpose: checks only the powers up to two to the twenty-ninth.
    power = 1
    for _ in range(30):
        if power == n:
            return True
        power *= 2
    return False
