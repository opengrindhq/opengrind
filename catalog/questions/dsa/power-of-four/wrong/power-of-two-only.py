def is_power_of_four(n: int) -> bool:
    # Wrong on purpose: this accepts every power of two, including the ones with an odd exponent.
    return n > 0 and (n & (n - 1)) == 0
