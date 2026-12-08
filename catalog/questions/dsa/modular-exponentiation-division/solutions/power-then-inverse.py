def power_then_divide(a: int, b: int, c: int, m: int) -> int:
    if m == 1:
        return 0
    # Repeated squaring for A to the power B, modulo M.
    power = pow(a, b, m)
    # With exponent -1, Python's pow gives the inverse of C modulo M, since C and M are coprime.
    return power * pow(c, -1, m) % m
