def power_then_divide(a: int, b: int, c: int, m: int) -> int:
    # Wrong on purpose: Fermat's little theorem gives the inverse only when m is prime.
    return pow(a, b, m) * pow(c, m - 2, m) % m
