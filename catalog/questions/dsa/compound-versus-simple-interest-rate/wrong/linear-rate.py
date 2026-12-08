def find_rate(principal: int, difference: int) -> int:
    # Wrong on purpose: reads the gap as if it were one year of simple interest.
    return 100 * difference // principal
