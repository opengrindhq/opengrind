def is_power_of_four(n: int) -> bool:
    # Wrong on purpose: divisibility by four is checked once, and nothing else.
    return n > 0 and n % 4 == 0
