def is_power_of_two(n: int) -> bool:
    # Only a positive number can have a single set bit; n - 1 flips that bit and sets the ones below it.
    return n > 0 and (n & (n - 1)) == 0
