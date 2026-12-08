def is_power_of_two(n: int) -> bool:
    # Wrong on purpose: every positive even number is treated as a power of two.
    return n > 0 and n % 2 == 0
