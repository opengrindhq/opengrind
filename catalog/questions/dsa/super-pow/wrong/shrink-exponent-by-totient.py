def super_pow(a, b):
    # Wrong on purpose: the exponent is shrunk modulo 1140, as if a and 1337 were always coprime.
    exponent = 0
    for digit in b:
        value = exponent * 10 + digit
        exponent = value % 1140
    return pow(a, exponent, 1337)
